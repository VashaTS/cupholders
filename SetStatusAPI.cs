using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

// Sets a machine status in Hydra via MES.API Provider: POST /MachineAPI/SetStatusWithPerson
// Request body: { "key": <BM>, "status": <status code>, "cardNumber": <personal/card number> }
// Response:     { "Status": "Okay", "ErrorMessage": "..." }
public class setStatusAPI
{
    // Only these statuses may be set from the app (code -> text shown in the app until Hydra is re-read).
    public static readonly Dictionary<string, string> AllowedStatuses = new Dictionary<string, string>
    {
        { "20", "PRZEZBRAJANIE" },
        { "50", "BRAK OBSADY" },
        { "80", "KONSERWACJA" },
    };

    public class Result
    {
        public bool ok { get; set; }
        public string error { get; set; }
        public machStatus machStatus { get; set; }
    }

    private class MesResult
    {
        [JsonPropertyName("Status")] public string Status { get; set; }
        [JsonPropertyName("ErrorMessage")] public string ErrorMessage { get; set; }
    }

    public class Command : IRequest<Result>
    {
        public string bm { get; set; } = string.Empty;
        public string status { get; set; } = string.Empty;
        public string cardNumber { get; set; } = string.Empty;
    }

    public class Handler : IRequestHandler<Command, Result>
    {
        private readonly IConfiguration _configuration;
        private readonly LocalData _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public Handler(IConfiguration configuration, LocalData context, IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
        {
            var bm = (request.bm ?? string.Empty).Trim();
            var status = (request.status ?? string.Empty).Trim();
            var cardNumber = (request.cardNumber ?? string.Empty).Trim();

            if (!AllowedStatuses.ContainsKey(status))
                return new Result { ok = false, error = "Niedozwolony status." };
            if (cardNumber.Length == 0 || cardNumber.Length > 20 || !cardNumber.All(char.IsLetterOrDigit))
                return new Result { ok = false, error = "Nieprawidłowy numer osobowy." };

            // Find the machine this BM belongs to (mach.bm is comma separated, e.g. TS-44).
            // Only BMs configured for a machine in this app are accepted.
            var machines = await _context.Machines
                .Where(m => m.bm != null && m.bm != "")
                .Select(m => new { m.bm, m.hydraKey })
                .ToListAsync(cancellationToken);
            var machine = bm.Length == 0 ? null : machines
                .FirstOrDefault(m => m.bm.Split(',').Any(x => x.Trim() == bm));
            if (machine == null)
                return new Result { ok = false, error = "Nieznana maszyna (BM)." };
            if (string.IsNullOrWhiteSpace(machine.hydraKey))
                return new Result { ok = false, error = "Maszyna nie ma ustawionego klucza Hydra (hydraKey)." };

            // Hydra's "key" is the machine's hydraKey, not the BM. One key per machine, or comma separated
            // in the same order as bm when a machine has several BMs (e.g. TS-44: bm "A,B", hydraKey "KA,KB").
            var bms = machine.bm.Split(',').Select(x => x.Trim()).ToList();
            var keys = machine.hydraKey.Split(',').Select(x => x.Trim()).ToList();
            int idx = bms.IndexOf(bm);
            var hk = (idx >= 0 && idx < keys.Count) ? keys[idx] : keys[0];

            var client = _httpClientFactory.CreateClient();
            string hydraKey = _configuration["ApiKeys:hydra"]; // API Portal subscription key
            client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", hydraKey);
            var body = new { cardNumber = cardNumber, status = status, key = hk };

            HttpResponseMessage response = await client.PostAsJsonAsync(
                "https://api.phoenixcontact.com/mes-api/v1/MachineAPI/SetStatusWithPerson", body, cancellationToken);
            string json = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] SetStatusWithPerson {bm} -> {status}: HTTP {(int)response.StatusCode} {json}");
                return new Result { ok = false, error = $"Błąd Hydra API (HTTP {(int)response.StatusCode})." };
            }

            MesResult mes = null;
            try { mes = JsonSerializer.Deserialize<MesResult>(json); } catch (JsonException) { }
            if (mes == null || !string.Equals(mes.Status, "Okay", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] SetStatusWithPerson {bm} -> {status}: {json}");
                return new Result { ok = false, error = string.IsNullOrWhiteSpace(mes?.ErrorMessage) ? "Hydra odrzuciła zmianę statusu." : mes.ErrorMessage };
            }

            // Show the new status right away; mark the cache so Hydra is re-read in ~2 minutes
            // (getStatusAPI treats entries older than 10 minutes as stale).
            var saved = await _context.MachStatuses.FirstOrDefaultAsync(x => x.bm == bm, cancellationToken);
            if (saved == null)
            {
                saved = new machStatus { bm = bm, ts = string.Empty };
                _context.MachStatuses.Add(saved);
            }
            saved.status = AllowedStatuses[status];
            saved.statusCode = status;
            saved.lastUpd = DateTime.UtcNow.AddMinutes(-8);
            await _context.SaveChangesAsync(cancellationToken);

            return new Result { ok = true, machStatus = saved };
        }
    }
}
