using System;
using System.Collections.Generic;
using System.Linq;

public static class CampusKnowledgeRules
{
    public const string RuleAccessViaExternalEntrance = "access_via_external_entrance";
    public const string RuleAccessViaBuildingK = "access_via_building_k";
    public const string RuleUpperFloorAccess = "upper_floor_access";
    public const string RuleManualMapUpdate = "manual_map_update";

    public static readonly string[] GlobalSystemRules =
    {
        "Nu inventa locații, clădiri, intrări sau trasee.",
        "Alege doar din entitățile candidate primite în context.",
        "Dacă există ambiguitate, cere clarificare.",
        "Nu calcula traseul. Navigația este deterministă și separată de AI.",
        "Răspunsurile trebuie să fie scurte, clare și orientate spre acțiune.",
        "Dacă utilizatorul întreabă în engleză sau aplicația este setată pe engleză, răspunde în engleză."
    };

    public static List<CampusEntity> BuildManualEntities()
    {
        var list = new List<CampusEntity>();

        // -------------------------
        // CLĂDIRI / CORPURI
        // -------------------------

        list.Add(MakeBuilding(
            id: "corp_a",
            displayName: "Corpul A",
            buildingId: "A",
            destinationLabel: "Corp A",
            preferredEntranceId: "A_MAIN",
            aliases: new[] { "a", "corp a", "corpul a" },
            description: "Corp universitar din campusul USV."
        ));

        list.Add(MakeBuilding(
            id: "corp_b",
            displayName: "Corpul B",
            buildingId: "B",
            destinationLabel: "Corp B",
            preferredEntranceId: "B_MAIN",
            aliases: new[] { "b", "corp b", "corpul b" },
            description: "Corp universitar din campusul USV."
        ));

        list.Add(MakeBuilding(
            id: "corp_c",
            displayName: "Corpul C",
            buildingId: "C",
            destinationLabel: "Corp C",
            preferredEntranceId: "C_MAIN",
            aliases: new[] { "c", "corp c", "corpul c" },
            description: "Corp universitar din campusul USV."
        ));

        list.Add(MakeBuilding(
            id: "corp_ch",
            displayName: "Corpul CH",
            buildingId: "CH",
            destinationLabel: "Corp CH",
            preferredEntranceId: "CH_MAIN",
            aliases: new[] { "ch", "corp ch", "corpul ch" },
            description: "Corp nou adăugat în modelul campusului."
        ));

        list.Add(MakeBuilding(
            id: "corp_d",
            displayName: "Corpul D",
            buildingId: "D",
            destinationLabel: "Corp D",
            preferredEntranceId: "D_MAIN",
            aliases: new[] { "d", "corp d", "corpul d" },
            description: "Corp universitar din campusul USV."
        ));

        list.Add(MakeBuilding(
            id: "corp_e",
            displayName: "Corpul E",
            buildingId: "E",
            destinationLabel: "Corp E",
            preferredEntranceId: "E_MAIN",
            aliases: new[] { "e", "corp e", "corpul e" },
            description: "Corp universitar din campusul USV."
        ));

        list.Add(MakeBuilding(
            id: "corp_f",
            displayName: "Corpul F",
            buildingId: "F",
            destinationLabel: "Corp F",
            preferredEntranceId: "F_MAIN",
            aliases: new[] { "f", "corp f", "corpul f" },
            description: "Corp universitar în care se află, între altele, Radio USV și Auditorium Joseph Schmidt."
        ));

        list.Add(MakeBuilding(
            id: "corp_h",
            displayName: "Corpul H",
            buildingId: "H",
            destinationLabel: "Corp H",
            preferredEntranceId: "H_MAIN",
            aliases: new[] { "h", "corp h", "corpul h" },
            description: "Corp universitar din campusul USV."
        ));

        list.Add(MakeBuilding(
            id: "corp_j",
            displayName: "Corpul J",
            buildingId: "J",
            destinationLabel: "Corp J",
            preferredEntranceId: "J_MAIN",
            aliases: new[] { "j", "corp j", "corpul j" },
            description: "Corp universitar din campusul USV."
        ));

        list.Add(MakeBuilding(
            id: "corp_k",
            displayName: "Corpul K",
            buildingId: "K",
            destinationLabel: "Corp K",
            preferredEntranceId: "K_MAIN",
            aliases: new[] { "k", "corp k", "corpul k" },
            description: "Corp universitar în care se află complexul de natație și săli de kinetoterapie."
        ));

        list.Add(MakeBuilding(
            id: "corp_p",
            displayName: "Corpul P",
            buildingId: "P",
            destinationLabel: "Corp P",
            preferredEntranceId: "P_MAIN",
            aliases: new[] { "p", "corp p", "corpul p" },
            description: "Corp nou adăugat în modelul campusului."
        ));

        list.Add(MakeBuilding(
            id: "corp_pb",
            displayName: "Corpul PB",
            buildingId: "PB",
            destinationLabel: "Corp PB",
            preferredEntranceId: "PB_MAIN",
            aliases: new[] { "pb", "corp pb", "corpul pb" },
            description: "Corp universitar din campusul USV."
        ));

        list.Add(MakeBuilding(
            id: "corp_l",
            displayName: "Corpul L",
            buildingId: "Corp L",
            destinationLabel: "Corp L",
            preferredEntranceId: "L_MAIN",
            aliases: new[] { "l", "corp l", "corpul l" },
            description: "Corp dedicat unor facilități sportive."
        ));

        list.Add(MakeBuilding(
            id: "camin_c1",
            displayName: "Căminul C1",
            buildingId: "C1",
            destinationLabel: "Corp C1",
            preferredEntranceId: "C1_MAIN",
            aliases: new[] { "c1", "camin c1", "cămin c1", "corp c1" },
            description: "Cămin studențesc din campusul USV."
        ));

        list.Add(MakeBuilding(
            id: "camin_c2",
            displayName: "Căminul C2",
            buildingId: "C2",
            destinationLabel: "Corp C2",
            preferredEntranceId: "C2_MAIN",
            aliases: new[] { "c2", "camin c2", "cămin c2", "corp c2" },
            description: "Cămin studențesc din campusul USV."
        ));

        list.Add(MakeBuilding(
            id: "camin_c4",
            displayName: "Căminul C4",
            buildingId: "C4",
            destinationLabel: "Corp C4",
            preferredEntranceId: "C4_MAIN",
            aliases: new[] { "c4", "camin c4", "cămin c4", "corp c4" },
            description: "Cămin studențesc din campusul USV."
        ));

        list.Add(MakeBuilding(
            id: "camin_c5",
            displayName: "Căminul C5",
            buildingId: "C5",
            destinationLabel: "Corp C5",
            preferredEntranceId: "C5_MAIN",
            aliases: new[] { "c5", "camin c5", "cămin c5", "corp c5" },
            description: "Cămin studențesc din campusul USV."
        ));

        list.Add(MakeBuilding(
            id: "restaurant",
            displayName: "Cantină / Restaurant",
            buildingId: "Restaurant",
            destinationLabel: "Cantină",
            preferredEntranceId: "Restaurant_MAIN",
            aliases: new[] { "cantina", "cantină", "restaurant", "cafeteria" },
            description: "Zona de masă / cantină din campusul USV."
        ));

        // -------------------------
        // PUNCTE DE INTERES / LOCAȚII SPECIALE
        // -------------------------

        list.Add(MakePoi(
            id: "biblioteca",
            displayName: "Biblioteca USV – Corp E",
            buildingId: "E",
            destinationLabel: "Bibliotecă, Corp E",
            preferredEntranceId: "E_MAIN",
            aliases: new[]
            {
                "biblioteca",
                "bibliotecă",
                "biblioteca usv",
                "bibliotecă usv",
                "biblioteca principala",
                "biblioteca principală",
                "biblioteca centrala",
                "biblioteca centrală",
                "biblioteca corp e",
                "biblioteca din corpul e",
                "library",
                "usv library",
                "university library",
                "library building e"
            },
            description: "Biblioteca principală a universității, aflată în Corpul E. Destinație interioară accesibilă prin intrarea exterioară relevantă.",
            specialRules: new[] { RuleAccessViaExternalEntrance }
        ));

        list.Add(MakePoi(
            id: "biblioteca_flsc_corp_a",
            displayName: "Biblioteca FLSC – Corp A",
            buildingId: "A",
            destinationLabel: "Biblioteca FLSC, Corp A",
            preferredEntranceId: "A_MAIN",
            aliases: new[]
            {
                "biblioteca",
                "bibliotecă",
                "biblioteca flsc",
                "bibliotecă flsc",
                "biblioteca litere",
                "biblioteca de litere",
                "biblioteca facultatii de litere",
                "biblioteca facultății de litere",
                "biblioteca corp a",
                "biblioteca din corpul a",
                "sala de lectura flsc",
                "sală de lectură flsc",
                "sala de lectura corp a",
                "sală de lectură corp a",
                "library",
                "flsc library",
                "letters library",
                "library building a"
            },
            description: "Biblioteca / sala de lectură asociată Facultății de Litere și Științe ale Comunicării, aflată în Corpul A, la etajul 1. Aplicația oferă ghidare până la intrarea exterioară potrivită.",
            specialRules: new[] { RuleAccessViaExternalEntrance, RuleUpperFloorAccess }
        ));

        list.Add(MakePoi(
            id: "aula_magna",
            displayName: "Aula Magna",
            buildingId: "A",
            destinationLabel: "Aula Magna, Corp A",
            preferredEntranceId: "A_MAIN",
            aliases: new[] { "aula magna", "aula", "magna", "aula corp a" },
            description: "Sală reprezentativă a universității, tratată ca destinație interioară.",
            specialRules: new[] { RuleAccessViaExternalEntrance }
        ));

        list.Add(MakePoi(
            id: "observator",
            displayName: "Observator",
            buildingId: "Observator",
            destinationLabel: "Observator",
            preferredEntranceId: "Observator_MAIN",
            aliases: new[] { "observator", "observatory" },
            description: "Observatorul universității."
        ));

        list.Add(MakePoi(
            id: "auditorium_joseph_schmidt",
            displayName: "Auditorium Joseph Schmidt",
            buildingId: "F",
            destinationLabel: "Auditorium Joseph Schmidt, Corp F",
            preferredEntranceId: "F_MAIN",
            aliases: new[] { "auditorium", "auditorium joseph schmidt", "joseph schmidt", "schmidt", "auditorium f", "sala auditorium" },
            description: "Sală de concerte și evenimente în Corpul F."
        ));

        list.Add(MakePoi(
            id: "radio_usv",
            displayName: "Radio USV",
            buildingId: "F",
            destinationLabel: "Radio USV, Corp F",
            preferredEntranceId: "F_MAIN",
            aliases: new[] { "radio usv", "radio", "studio radio", "usv radio" },
            description: "Studio / spațiu Radio USV în Corpul F."
        ));

        list.Add(MakePoi(
            id: "foaier_f",
            displayName: "Foaier, Corp F",
            buildingId: "F",
            destinationLabel: "Foaier, Corp F",
            preferredEntranceId: "F_MAIN",
            aliases: new[] { "foaier", "foaier f", "foaier corp f" },
            description: "Foaierul din Corpul F."
        ));

        list.Add(MakePoi(
            id: "complex_natatie",
            displayName: "Complexul de natație",
            buildingId: "K",
            destinationLabel: "Bazin, Corp K",
            preferredEntranceId: "K_MAIN",
            aliases: new[]
{
    "bazin",
    "piscina",
    "piscină",
    "bazin corp k",
    "bazin k",
    "complex de natatie",
    "complex de natație",
    "complexul de natatie",
    "complexul de natație",
    "natație",
    "natatie"
},
            description: "Complexul de natație se află în Corpul K și se accesează prin Corpul K, la etajul 1.",
            specialRules: new[] { RuleAccessViaBuildingK, RuleUpperFloorAccess }
        ));

        list.Add(MakePoi(
    id: "sala_de_sport",
    displayName: "Sală de sport",
    buildingId: "Sala Sport",
    destinationLabel: "Sala de Sport",
    preferredEntranceId: "SalaSport_MAIN",
    aliases: new[]
    {
        "sala de sport",
        "sală de sport",
        "sport",
        "sala sport",
        "sala de educatie fizica",
        "sala de educație fizică",
        "educatie fizica",
        "educație fizică",
        "sala mare"
    },
    description: "Sala de sport din campusul USV."
));

        list.Add(MakePoi(
            id: "sala_fitness",
            displayName: "Sală de fitness",
            buildingId: "Corp L",
            destinationLabel: "Sală de Fitness, Corp L",
            preferredEntranceId: "L_MAIN",
            aliases: new[] { "fitness", "sala fitness", "sală fitness", "sala de fitness", "sală de fitness", "gym" },
            description: "Facilitate sportivă în Corpul L."
        ));

        list.Add(MakePoi(
    id: "parcul_universitatii",
    displayName: "Parcul Universității",
    buildingId: "Parc",
    destinationLabel: "Parcul Universității",
    preferredEntranceId: "Parc_MAIN",
    aliases: new[]
    {
        "parc",
        "parcul",
        "parcul universitatii",
        "parcul universității",
        "parcul usv",
        "parc usv",
        "centrul parcului"
    },
    description: "Parcul Universității este o zonă exterioară din campusul USV."
));

        // -------------------------
        // ADMINISTRATIV / FACULTĂȚI / ADMITERE
        // -------------------------

        AddFacultyAdminGroup(
            list,
            facultyKey: "fiesc",
            facultyShort: "FIESC",
            facultyFull: "Inginerie Electrică și Știința Calculatoarelor",
            buildingId: "D",
            destinationBuildingLabel: "Corp D",
            preferredEntranceId: "D_MAIN",
            aliases: new[]
            {
        "calculatoare", "cti", "automatica", "automatică",
        "electronica", "electronică", "inginerie electrica", "inginerie electrică",
        "computer science", "computers", "automation", "electronics", "electrical engineering"
            });

        AddFacultyAdminGroup(
            list,
            facultyKey: "fdsa",
            facultyShort: "FDSA",
            facultyFull: "Drept și Științe Administrative",
            buildingId: "E",
            destinationBuildingLabel: "Corp E",
            preferredEntranceId: "E_MAIN",
            aliases: new[]
            {
        "drept", "stiinte administrative", "științe administrative",
        "administratie publica", "administrație publică",
        "law", "administrative sciences", "public administration"
            });

        AddFacultyAdminGroup(
            list,
            facultyKey: "feaa",
            facultyShort: "FEAA",
            facultyFull: "Economie, Administrație și Afaceri",
            buildingId: "H",
            destinationBuildingLabel: "Corp H",
            preferredEntranceId: "H_MAIN",
            aliases: new[]
            {
        "economie", "administratie si afaceri", "administrație și afaceri",
        "contabilitate", "marketing", "afaceri",
        "economics", "business", "accounting"
            });

        AddFacultyAdminGroup(
            list,
            facultyKey: "fia",
            facultyShort: "FIA",
            facultyFull: "Inginerie Alimentară",
            buildingId: "E",
            destinationBuildingLabel: "Corp E",
            preferredEntranceId: "E_MAIN",
            aliases: new[]
            {
        "inginerie alimentara", "inginerie alimentară", "alimentara", "alimentară",
        "food engineering", "food science"
            });

        AddFacultyAdminGroup(
            list,
            facultyKey: "fimar",
            facultyShort: "FIMAR",
            facultyFull: "Inginerie Mecanică, Autovehicule și Robotică",
            buildingId: "B",
            destinationBuildingLabel: "Corp B",
            preferredEntranceId: "B_MAIN",
            aliases: new[]
            {
        "fim", "inginerie mecanica", "inginerie mecanică",
        "autovehicule", "robotica", "robotică", "mecanica", "mecanică",
        "mechanical engineering", "vehicles", "automotive", "robotics"
            });

        AddFacultyAdminGroup(
            list,
            facultyKey: "flsc",
            facultyShort: "FLSC",
            facultyFull: "Litere și Științe ale Comunicării",
            buildingId: "A",
            destinationBuildingLabel: "Corp A",
            preferredEntranceId: "A_MAIN",
            aliases: new[]
            {
        "litere", "stiinte ale comunicarii", "științe ale comunicării",
        "comunicare", "jurnalism", "romana", "română",
        "letters", "communication sciences", "communication", "journalism", "romanian"
            });

        AddFacultyAdminGroup(
            list,
            facultyKey: "fmsb",
            facultyShort: "FMSB",
            facultyFull: "Medicină și Științe Biologice",
            buildingId: "E",
            destinationBuildingLabel: "Corp E",
            preferredEntranceId: "E_MAIN",
            aliases: new[]
            {
        "medicina", "medicină", "stiinte biologice", "științe biologice",
        "biologie", "nutritie", "nutriție",
        "medicine", "biological sciences", "biology", "nutrition"
            });

        AddFacultyAdminGroup(
            list,
            facultyKey: "silvicultura",
            facultyShort: "Silvicultură",
            facultyFull: "Silvicultură",
            buildingId: "E",
            destinationBuildingLabel: "Corp E",
            preferredEntranceId: "E_MAIN",
            aliases: new[]
            {
        "silvicultura", "silvicultură", "paduri", "păduri", "forestier",
        "forestry", "forest", "forests"
            });

        AddFacultyAdminGroup(
            list,
            facultyKey: "fpse",
            facultyShort: "FPSE",
            facultyFull: "Psihologie și Științe ale Educației",
            buildingId: "P",
            destinationBuildingLabel: "Corp P",
            preferredEntranceId: "P_MAIN",
            aliases: new[]
            {
        "fse", "psihologie", "stiinte ale educatiei", "științe ale educației",
        "educatie", "educație", "pedagogie",
        "psychology", "education sciences", "education", "pedagogy"
            });
        return list;
    }

    public static void ApplyKnownCorrections(CampusEntity entity)
    {
        if (entity == null || string.IsNullOrWhiteSpace(entity.destinationLabel))
            return;

        string label = CampusEntity.Normalize(entity.destinationLabel);

        // Corecție veche Smith -> Schmidt
        if (label == CampusEntity.Normalize("Auditorium Joseph Smith, Corp F"))
        {
            entity.displayName = "Auditorium Joseph Schmidt";
            entity.destinationLabel = "Auditorium Joseph Schmidt, Corp F";
            entity.buildingId = "F";
            entity.preferredEntranceId = "F_MAIN";
            entity.entityType = CampusEntityType.PointOfInterest;
            entity.shortDescription = "Sală de concerte și evenimente în Corpul F.";
            entity.aliases = MergeAliases(entity.aliases,
                "auditorium",
                "auditorium joseph schmidt",
                "joseph schmidt",
                "schmidt",
                "auditorium f",
                "sala auditorium",
                "complexul de natatie",
                "complexul de natație"
            );
        }

        // Corecție bazin / complex de natație -> Corp K
        if (label == CampusEntity.Normalize("Bazin, Corp K"))
        {
            entity.displayName = "Complexul de natație";
            entity.destinationLabel = "Bazin, Corp K";
            entity.buildingId = "K";
            entity.preferredEntranceId = "K_MAIN";
            entity.entityType = CampusEntityType.PointOfInterest;
            entity.shortDescription = "Complexul de natație se află în Corpul K și se accesează prin Corpul K, la etajul 1.";
            entity.specialRules = MergeAliases(entity.specialRules,
                RuleAccessViaBuildingK,
                RuleUpperFloorAccess
            );
            entity.aliases = MergeAliases(entity.aliases,
                "bazin",
                "piscina",
                "piscină",
                "bazin corp k",
                "bazin k",
                "complex de natatie",
                "complex de natație",
                "natație",
                "natatie"
            );
        }

        // Corpuri noi
        if (label == CampusEntity.Normalize("Corp P"))
        {
            entity.displayName = "Corpul P";
            entity.entityType = CampusEntityType.Building;
            entity.shortDescription = "Corp nou adăugat în modelul campusului.";
            entity.specialRules = MergeAliases(entity.specialRules, RuleManualMapUpdate);
        }

        if (label == CampusEntity.Normalize("Corp CH"))
        {
            entity.displayName = "Corpul CH";
            entity.entityType = CampusEntityType.Building;
            entity.shortDescription = "Corp nou adăugat în modelul campusului.";
            entity.specialRules = MergeAliases(entity.specialRules, RuleManualMapUpdate);
        }
    }

    public static CampusEntityType GuessEntityType(string displayLabel, string buildingId)
    {
        string label = CampusEntity.Normalize(displayLabel);
        string building = CampusEntity.Normalize(buildingId);

        if (label.StartsWith("sala "))
            return CampusEntityType.SpecialLocation;

        if (label.Contains("corp "))
            return CampusEntityType.Building;

        if (building.StartsWith("c") && (building == "c1" || building == "c2" || building == "c4" || building == "c5"))
            return CampusEntityType.Dorm;

        return CampusEntityType.PointOfInterest;
    }

    static CampusEntity MakeBuilding(
        string id,
        string displayName,
        string buildingId,
        string destinationLabel,
        string preferredEntranceId,
        string[] aliases,
        string description)
    {
        return new CampusEntity
        {
            id = id,
            displayName = displayName,
            buildingId = buildingId,
            destinationLabel = destinationLabel,
            preferredEntranceId = preferredEntranceId,
            entityType = CampusEntityType.Building,
            shortDescription = description,
            aliases = BuildBuildingAliases(buildingId, aliases),
            keywords = new[] { buildingId, "corp", "cladire", "clădire", "building", "block" },
            specialRules = Array.Empty<string>(),
            canShowOnMap = true,
            canStartNavigation = true
        };
    }

    static CampusEntity MakePoi(
        string id,
        string displayName,
        string buildingId,
        string destinationLabel,
        string preferredEntranceId,
        string[] aliases,
        string description,
        string[] specialRules = null)
    {
        return new CampusEntity
        {
            id = id,
            displayName = displayName,
            buildingId = buildingId,
            destinationLabel = destinationLabel,
            preferredEntranceId = preferredEntranceId,
            entityType = CampusEntityType.PointOfInterest,
            shortDescription = description,
            aliases = AddEnglishPoiAliases(id, aliases),
            keywords = new[] { buildingId, "locatie", "locație", "location", "punct de interes", "point of interest", "campus" },
            specialRules = specialRules ?? Array.Empty<string>(),
            canShowOnMap = true,
            canStartNavigation = true
        };
    }


    static string[] BuildBuildingAliases(string buildingId, string[] aliases)
    {
        string clean = (buildingId ?? string.Empty).Replace("Corp", string.Empty).Trim();
        string lower = clean.ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(clean))
            return aliases ?? Array.Empty<string>();

        return MergeAliases(aliases,
            $"building {lower}",
            $"building {clean}",
            $"{lower} building",
            $"block {lower}",
            $"corp {lower}",
            $"corpul {lower}",
            $"usv building {lower}"
        );
    }

    static string[] AddEnglishPoiAliases(string id, string[] aliases)
    {
        switch (id)
        {
            case "biblioteca":
                return MergeAliases(aliases, "library", "university library", "usv library", "main library", "central library");
            case "biblioteca_flsc_corp_a":
                return MergeAliases(aliases, "library", "flsc library", "letters library", "library building a", "reading room flsc");
            case "aula_magna":
                return MergeAliases(aliases, "aula magna", "main hall", "great hall", "aula magna hall");
            case "observator":
                return MergeAliases(aliases, "observatory", "usv observatory");
            case "auditorium_joseph_schmidt":
                return MergeAliases(aliases, "auditorium", "auditorium joseph schmidt", "joseph schmidt auditorium", "event hall", "concert hall");
            case "complex_natatie":
                return MergeAliases(aliases, "swimming pool", "pool", "swimming complex", "natatorium", "indoor pool");
            case "sala_de_sport":
                return MergeAliases(aliases, "sports hall", "sport hall", "gymnasium", "sports room", "sports arena");
            case "sala_fitness":
                return MergeAliases(aliases, "fitness room", "fitness hall", "gym", "fitness center");
            case "parcul_universitatii":
                return MergeAliases(aliases, "university park", "usv park", "park", "campus park");
            case "restaurant":
                return MergeAliases(aliases, "canteen", "cafeteria", "restaurant", "dining hall", "food court");
            default:
                return aliases ?? Array.Empty<string>();
        }
    }

    static string[] MergeAliases(string[] existing, params string[] values)
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (existing != null)
        {
            foreach (var item in existing)
            {
                if (!string.IsNullOrWhiteSpace(item))
                    set.Add(item.Trim());
            }
        }

        if (values != null)
        {
            foreach (var item in values)
            {
                if (!string.IsNullOrWhiteSpace(item))
                    set.Add(item.Trim());
            }
        }

        var result = new string[set.Count];
        set.CopyTo(result);
        return result;
    }

    static void AddFacultyAdminGroup(
    List<CampusEntity> list,
    string facultyKey,
    string facultyShort,
    string facultyFull,
    string buildingId,
    string destinationBuildingLabel,
    string preferredEntranceId,
    string[] aliases)
    {
        list.Add(MakePoi(
            id: $"secretariat_{facultyKey}",
            displayName: $"Secretariat {facultyShort}",
            buildingId: buildingId,
            destinationLabel: $"Secretariat {facultyShort}, {destinationBuildingLabel}",
            preferredEntranceId: preferredEntranceId,
            aliases: BuildAdminAliases("secretariat", facultyShort, facultyFull, aliases),
            description: $"Secretariatul {facultyShort} este asociat {destinationBuildingLabel}. Aplicația oferă ghidare până la intrarea principală a corpului.",
            specialRules: new[] { RuleAccessViaExternalEntrance }
        ));

        list.Add(MakePoi(
            id: $"decanat_{facultyKey}",
            displayName: $"Decanat {facultyShort}",
            buildingId: buildingId,
            destinationLabel: $"Decanat {facultyShort}, {destinationBuildingLabel}",
            preferredEntranceId: preferredEntranceId,
            aliases: BuildAdminAliases("decanat", facultyShort, facultyFull, aliases),
            description: $"Decanatul {facultyShort} este asociat {destinationBuildingLabel}. Aplicația oferă ghidare până la intrarea principală a corpului.",
            specialRules: new[] { RuleAccessViaExternalEntrance }
        ));

        list.Add(MakePoi(
            id: $"admitere_{facultyKey}",
            displayName: $"Admitere {facultyShort}",
            buildingId: buildingId,
            destinationLabel: $"Admitere {facultyShort}, {destinationBuildingLabel}",
            preferredEntranceId: preferredEntranceId,
            aliases: BuildAdminAliases("admitere", facultyShort, facultyFull, aliases),
            description: $"Pentru admiterea la {facultyShort}, aplicația poate ghida utilizatorul către {destinationBuildingLabel}. Sala sau biroul exact trebuie verificat în informațiile oficiale de admitere.",
            specialRules: new[] { RuleAccessViaExternalEntrance }
        ));
    }

    static string[] BuildAdminAliases(string intent, string facultyShort, string facultyFull, string[] aliases)
    {
        var result = new List<string>();

        string articulatedIntent = intent switch
        {
            "secretariat" => "secretariatul",
            "decanat" => "decanatul",
            "admitere" => "admiterea",
            _ => intent
        };

        result.Add($"{intent} {facultyShort}");
        result.Add($"{articulatedIntent} {facultyShort}");
        result.Add($"{intent} {facultyFull}");
        result.Add($"{articulatedIntent} {facultyFull}");
        result.Add($"{intent} facultatea {facultyFull}");

        string[] englishIntentAliases = intent switch
        {
            "secretariat" => new[] { "secretariat", "faculty office", "student office", "faculty secretariat", "secretary office" },
            "decanat" => new[] { "dean office", "dean's office", "deans office", "deanery" },
            "admitere" => new[] { "admission", "admissions", "admission office", "admissions office", "enrollment", "application office" },
            _ => new[] { intent }
        };

        foreach (var englishIntent in englishIntentAliases)
        {
            result.Add($"{englishIntent} {facultyShort}");
            result.Add($"{englishIntent} {facultyFull}");
        }

        if (aliases != null)
        {
            foreach (var alias in aliases)
            {
                if (string.IsNullOrWhiteSpace(alias))
                    continue;

                string clean = alias.Trim();
                result.Add($"{intent} {clean}");
                result.Add($"{articulatedIntent} {clean}");

                foreach (var englishIntent in englishIntentAliases)
                    result.Add($"{englishIntent} {clean}");
            }
        }

        return result
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }
}