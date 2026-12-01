using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Domain;
using Persistence.Migrations;

namespace Application.Core
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<effDay, effDay>();
            CreateMap<awariaFormy, awariaFormy>();
            CreateMap<gembaMember, gembaMember>();
            CreateMap<frqPrac, frqPrac>();
            CreateMap<projDay, projDay>();
            CreateMap<reportLink, reportLink>();
            CreateMap<KonstrLeadTime, KonstrLeadTime>();
            CreateMap<narzPomWLeg, narzPomWLeg>();
            CreateMap<updDate, updDate>();
            CreateMap<Domain.dostMasz, Domain.dostMasz>();
            CreateMap<additionalHoliday, additionalHoliday>();
            CreateMap<savedListaKontrolna, savedListaKontrolna>();
            CreateMap<termMBDM, termMBDM>();
            CreateMap<termZKBM7, termZKBM7>();
            CreateMap<przygAt1, przygAt1>();
            CreateMap<eskalacja, eskalacja>();
            // CreateMap<worker,worker>(); // HATE HATE HATE @ typescript class
            CreateMap<Domain.workerDay, Domain.workerDay>();
            CreateMap<obZast, obZast>();
            CreateMap<pracownik, pracownik>();
            CreateMap<pracDay, pracDay>();
            CreateMap<tdsetting, tdsetting>();
            CreateMap<efektywnosc, efektywnosc>();
            CreateMap<term, term>();
            CreateMap<termt, termt>();
            CreateMap<effMonth, effMonth>();
            CreateMap<hitrateMS6NF, hitrateMS6NF>();
            CreateMap<hitrateMS6ZK, hitrateMS6ZK>();
            CreateMap<termMB, termMB>();
            CreateMap<termDM, termDM>();
            CreateMap<termBMMonth, termBMMonth>();
            CreateMap<jakoscDane, jakoscDane>();
            CreateMap<Domain.zlecRekl, Domain.zlecRekl>();
            CreateMap<Domain.kzr, Domain.kzr>();
            CreateMap<NwDoSl, NwDoSl>();
            CreateMap<actionDefinition, actionDefinition>();
            CreateMap<maintAction, maintAction>();
            CreateMap<mach, mach>()
                // the client doesn't send hydraKey (set in SSMS); keep the stored value instead of overwriting it with null
                .ForMember(d => d.hydraKey, o => o.Condition(s => s.hydraKey != null));
            CreateMap<zadanie, zadanie>();
            CreateMap<sett, sett>();
            CreateMap<termNap, termNap>();
            CreateMap<leadTime, leadTime>();
            CreateMap<temnNFmies, temnNFmies>();
            CreateMap<tol, tol>();
            CreateMap<userdisppref, userdisppref>();
            CreateMap<ToolItem, ToolItem>();
            CreateMap<mczrwItem, mczrwItem>();
            CreateMap<mpkItem, mpkItem>();
            CreateMap<changeReq, changeReq>();
            CreateMap<ProjLeadTime, ProjLeadTime>();
            CreateMap<dotEntry, dotEntry>();
            CreateMap<ProjWNarz, ProjWNarz>();
            CreateMap<przyrzad, przyrzad>();
            CreateMap<osobaSob, osobaSob>();
            CreateMap<user,user>();
        }
    }
}