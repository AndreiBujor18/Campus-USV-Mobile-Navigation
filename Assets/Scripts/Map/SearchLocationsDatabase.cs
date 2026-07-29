using System;
using System.Collections.Generic;
using System.Linq;

public static class SearchLocationsDatabase
{
    public static SearchLocationData[] Build()
    {
        var list = new List<SearchLocationData>();

        AddBuildingEntries(list);

        // -------------------------
        // SALI PE CORPURI
        // -------------------------

        AddRoomsFromText(list, "A", "A_MAIN", @"
A002
A003
A004
A007
A008
A009
A010
A012
A013
A017
A018
A019
A022
A026
A027
A033
A034
A035
A036a
A037a
A037b
A038
A039
A040
A047
A105
A108
A109
A110
A111
A112
A113
A114
A115
A116
A117
A118
A119
A120
A121
A122
A125
A126
A127
A128
A200
A201
A202
A203
A204
A205
A206
A208
A209
A210
A301
A302
SL (A103)
SPB (A047)
");

        AddRoomsFromText(list, "B", "B_MAIN", @"
B004 Lab Ch
B006 Lab MF
B007 Lab MU
B008 Lab TMT
B011 Lab DispTeh
B012 Lab PDPR
B013 Lab TehnFab
B014 Lab CFAC
B101
B103 Lab SRA
B104 Lab OM+Trib
B108 Lab Mecs+DS
B110a Lab SAHP
B112 Lab MA+DA
B113 Lab BIA
B201 Lab GAC+IG
B202 Lab DT+GD
B203 Lab SIM
B209 Lab Mec
B213 Lab RM
B301
B302
B303
B304
B305 Lab Fiz
B307 Sala Curs
B308 Lab SMCT
B309 Lab PAC+MN
B310 Sala Curs
B312
B313
FIM1
FIM2
Lab TM
");


        AddRoomsFromText(list, "C", "C_MAIN", @"
C001
C002
C003
C004
C005
C101
C102
C103
C104
C105
C107
C109
C201
C202
C203
C204
C205
C207
C209
C301
C302
C303
C304
C305
C306
C307
C401d
C404
C405
C406
C407
C408
C409
");


        AddRoomsFromText(list, "CH", "CH_MAIN", @"
CH1
CH2
CH3
CH4
LB1
LB2
LB3
LB4
");

        //AddRoomsFromText(list, "C1", "C1_MAIN", @"
        //Club
        //");

        //AddRoomsFromText(list, "Sala Sport", "SalaSport_MAIN", @"
        //sport
        //");

        //AddRoomsFromText(list, "C4", "C4_MAIN", @"
        //Microcantina
        //");

        AddRoomsFromText(list, "PB", "PB_MAIN", @"
PB002
PB11bis
PB2
PB201
PB202
PB3
PB301
PB302
PB4
PB401
PB403
PB5
PB6
PB7
");

        //AddRoomsFromText(list, "Restaurant", "Restaurant_MAIN", @"
        //Restaurant
        //");

        AddRoomsFromText(list, "D", "D_MAIN", @"
D001
D003
D006
D008
D009
D011
D011a
D101
D101a
D106
D107
D109
D205
");

        AddRoomsFromText(list, "E", "E_MAIN", @"
E003
E005
E006
E015
E026
E032
E034
E036
E039
E101
E105
E106
E109
E110
E113
E116
E118
E119
E120
E123
E126
E129
E132
E201
E205
E206
E209
E210
E213
E215
E216
E217
E218
E219
E220
E223
E224
E227
E230
E233
E236
ED001
ED003
ED004
ED005
ED007
ED010
ED011
ED012
ED013
ED015
ED016
ED024
ED026
ED028-30
ED042
");

        //AddRoomsFromText(list, "F", "F_MAIN", @"
        //Foaier
        //");

        AddRoomsFromText(list, "H", "H_MAIN", @"
H001
H102
H105
H107
H108
H301
SC
");

        AddRoomsFromText(list, "J", "J_MAIN", @"
J1
J6
J7
");

        AddRoomsFromText(list, "K", "K_MAIN", @"
K102
K107
K210
");

        AddRoomsFromText(list, "N", "N_MAIN", @"
N108
");

        AddRoomsFromText(list, "Observator", "Observator_MAIN", @"
Obs. 1
Obs. 2
");

        AddRoomsFromText(list, "P", "P_MAIN", @"
P102
P103
P104
P202
P203
P204
P302
P303
P304
P305
");

        // -------------------------
        // LOCATII SPECIALE / ALIASURI
        // -------------------------

        //a
        AddNamed(list,
            displayLabel: "Aula Magna, Corp A",
            buildingId: "A",
            preferredEntranceId: "A_MAIN",
            aliases: new[]
            {
                "aula magna",
                "aula",
                "magna",
                "aula corp a",
                "aula a"
            });

        AddNamed(list,
            displayLabel: "Biblioteca FLSC, Corp A",
            buildingId: "A",
            preferredEntranceId: "A_MAIN",
            aliases: new[]
            {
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
                "flsc library",
                "letters library",
                "library building a",
                "reading room flsc"
            });


        //d
        AddNamed(list,
            displayLabel: "Amf. Dragomir Hurmuzescu, Corp D",
            buildingId: "D",
            preferredEntranceId: "D_MAIN",
            aliases: new[]
            {
                "dragomir hurmuzescu",
                "hurmuzescu",
                "amf dragomir hurmuzescu",
                "amf. dragomir hurmuzescu",
                "amf dh",
                "dh"
            });

        AddNamed(list,
            displayLabel: "Amf. Remus Răduleț, Corp D",
            buildingId: "D",
            preferredEntranceId: "D_MAIN",
            aliases: new[]
            {
                "remus",
                "remus radulet",
                "remus răduleț",
                "radulet",
                "răduleț",
                "amf remus",
                "amf. remus",
                "amf remus radulet",
                "amf. remus răduleț",
                "amf rr",
                "rr"
            });

        AddNamed(list,
            displayLabel: "Amf. Nicolae Boțan, Corp D",
            buildingId: "D",
            preferredEntranceId: "D_MAIN",
            aliases: new[]
            {
                "nicolae botan",
                "nicolae boțan",
                "botan",
                "boțan",
                "amf nicolae botan",
                "amf. nicolae boțan",
                "amf nb",
                "nb"
            });

        AddNamed(list,
            displayLabel: "Amf. Dimitrie Leonida, Corp D",
            buildingId: "D",
            preferredEntranceId: "D_MAIN",
            aliases: new[]
            {
                "dimitrie leonida",
                "leonida",
                "amf dimitrie leonida",
                "amf. dimitrie leonida",
                "amf dl",
                "dl"
            });

        AddNamed(list,
            displayLabel: "BookCafe, Corp D",
            buildingId: "D",
            preferredEntranceId: "D_MAIN",
            aliases: new[]
            {
                "book cafe",
                "bookcafe",
                "cafenea",
                "cafeneaua facultatii",
                "cafeneaua facultății",
                "cafe",
                "book"
            });

        //e

        AddNamed(list,
            displayLabel: "Aula E, Corp E",
            buildingId: "E",
            preferredEntranceId: "E_MAIN",
            aliases: new[]
            {
                "aula e",
                "aula corp e",
                "aula",
                "aulae"
            });

        AddNamed(list,
            displayLabel: "Bibliotecă, Corp E",
            buildingId: "E",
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
                "university library",
                "usv library",
                "main library",
                "central library",
                "library building e"
            });

        //f

        AddNamed(list,
            displayLabel: "Auditorium Joseph Schmidt, Corp F",
            buildingId: "F",
            preferredEntranceId: "F_MAIN",
            aliases: new[]
            {
                "auditorium",
                "auditorium joseph schmidt",
                "joseph schmidt",
                "schmidt",
                "auditorium f",
                "sala auditorium"
            });

        AddNamed(list,
            displayLabel: "Radio USV, Corp F",
            buildingId: "F",
            preferredEntranceId: "F_MAIN",
            aliases: new[]
            {
                "radio usv",
                "radio",
                "studio radio",
                "usv radio"
            });

        AddNamed(list,
            displayLabel: "Foaier, Corp F",
            buildingId: "F",
            preferredEntranceId: "F_MAIN",
            aliases: new[]
            {
                "foaier",
                "foaier f",
                "foaier corp f"
            });

        //k

        AddNamed(list,
            displayLabel: "Bazin, Corp K",
            buildingId: "K",
            preferredEntranceId: "K_MAIN",
            aliases: new[]
            {
                "bazin",
                "piscina",
                "piscină",
                "bazin corp k",
                "bazin k",
                "complex de natație",
                "complex de natatie",
                "complex",
                "natație",
                "swimming pool",
                "pool",
                "swimming complex",
                "natatorium"
            });

        // h

        AddNamed(list,
            displayLabel: "INCUBAF, Corp H",
            buildingId: "H",
            preferredEntranceId: "H_MAIN",
            aliases: new[]
            {
                "incubaf",
                "in cubaf",
                "incubaf corp h"
            });

        //cantina

        AddNamed(list,
            displayLabel: "Cantină",
            buildingId: "Restaurant",
            preferredEntranceId: "Restaurant_MAIN",
            aliases: new[]
            {
                "cantina",
                "cantină",
                "mancare",
                "mâncare",
                "cafeteria",
                "restaurant",
                "canteen",
                "dining hall",
                "food court"
            });

        // c1
        AddNamed(list,
            displayLabel: "PsihoConsil, Corp C1",
            buildingId: "C1",
            preferredEntranceId: "C1_MAIN",
            aliases: new[]
            {
                "psihoconsil",
                "psiho consil",
                "psiho",
                "consiliere",
                "cabinet psiho",
                "cabinet consiliere"
            });

        AddNamed(list,
            displayLabel: "Club, Corp C1",
            buildingId: "C1",
            preferredEntranceId: "C1_MAIN",
            aliases: new[]
            {
                "club",
                "club c1",
                "club camin",
                "club cămin"
            });

        // c4
        AddNamed(list,
            displayLabel: "Microcantină, Corp C4",
            buildingId: "C4",
            preferredEntranceId: "C4_MAIN",
            aliases: new[]
            {
                "microcantina",
                "microcantină",
                "cantina c4",
                "cantina camin",
                "cantina cămin",
                "c4 cantina",
                "c4-cantina"
            });

        ///camine in sine

        //c1
        AddNamed(list,
            displayLabel: "Cămin C1",
            buildingId: "C1",
            preferredEntranceId: "C1_MAIN",
            aliases: new[]
            {
        "c1",
                "camin c1",
                "cămin c1",
                "caminul c1",
                "căminul c1",
                "c1 camin",
                "c1 cămin",
                "camin 1",
                "cămin 1"
            });

        //c2
        AddNamed(list,
            displayLabel: "Cămin C2",
            buildingId: "C2",
            preferredEntranceId: "C2_MAIN",
            aliases: new[]
            {
                "c2",
                "camin c2",
                "cămin c2",
                "caminul c2",
                "căminul c2",
                "c2 camin",
                "c2 cămin",
                "camin 2",
                "cămin 2"
            });

        //c4

        AddNamed(list,
            displayLabel: "Cămin C4",
            buildingId: "C4",
            preferredEntranceId: "C4_MAIN",
            aliases: new[]
            {
                "c4",
                "camin c4",
                "cămin c4",
                "caminul c4",
                "căminul c4",
                "c4 camin",
                "c4 cămin",
                "camin 4",
                "cămin 4"
            });

        //c5
        AddNamed(list,
            displayLabel: "Cămin C5", //, Corp N
            buildingId: "N",
            preferredEntranceId: "N_MAIN",
            aliases: new[]
            {
                "c5",
                "camin c5",
                "cămin c5",
                "caminul c5",
                "căminul c5",
                "corp n",
                "camin n"
            });

        // sala sport
        AddNamed(list,
            displayLabel: "Sala de Sport",
            buildingId: "Sala Sport",
            preferredEntranceId: "SalaSport_MAIN",
            aliases: new[]
            {
        "sport",
        "sala sport",
        "sala de sport",
        "sala de educatie fizica",
        "sala de educație fizică",
        "educatie fizica",
        "educație fizică",
        "sala mare",
        "sports hall",
        "sport hall",
        "gymnasium"
            });

        // teren sport
        AddNamed(list,
            displayLabel: "Teren de Sport",
            buildingId: "Teren Sport",
            preferredEntranceId: "TerenSport_MAIN",
            aliases: new[]
            {
        "teren",
        "teren sport",
        "teren de sport",
        "stadion",
        "teren fotbal",
        "teren de fotbal",
        "teren baschet",
        "teren de baschet",
        "teren handbal",
        "teren exterior",
        "outdoor sport"
            });

        // fitness
        AddNamed(list,
            displayLabel: "Sală de Fitness, Corp L",
            buildingId: "Corp L",
            preferredEntranceId: "L_MAIN",
            aliases: new[]
            {
        "fitness",
        "sala fitness",
        "sala de fitness",
        "gym",
        "sala gym",
        "fitness center"
            });

        // forta
        AddNamed(list,
            displayLabel: "Sală de Forță, Corp L",
            buildingId: "Corp L",
            preferredEntranceId: "L_MAIN",
            aliases: new[]
            {
        "forta",
        "forță",
        "sala de forta",
        "sală de forță",
        "strength",
        "weights",
        "weight room",
        "gym hall"
            });

        AddNamed(list,
    displayLabel: "Parcul Universității",
    buildingId: "Parc",
    preferredEntranceId: "Parc_MAIN",
    aliases: new[]
    {
        "parc",
        "parcul",
        "parcul universitatii",
        "parcul universității",
        "parcul usv",
        "parc usv",
        "universitate parc",
        "centrul parcului",
        "university park",
        "usv park",
        "campus park",
        "park"
    });


        // -------------------------
        // ADMINISTRATIV / FACULTĂȚI / ADMITERE
        // -------------------------

        AddFacultyAdminGroup(
            list,
            facultyShort: "FIESC",
            facultyFull: "Inginerie Electrică și Știința Calculatoarelor",
            buildingId: "D",
            preferredEntranceId: "D_MAIN",
            aliases: new[]
            {
                "fiesc",
                "calculatoare",
                "cti",
                "automatica",
                "automatică",
                "electronica",
                "electronică",
                "inginerie electrica",
                "inginerie electrică",
                "sisteme electrice",
                "computer science",
                "computers",
                "automation",
                "electronics",
                "electrical engineering"
            });

        AddFacultyAdminGroup(
            list,
            facultyShort: "FDSA",
            facultyFull: "Drept și Științe Administrative",
            buildingId: "E",
            preferredEntranceId: "E_MAIN",
            aliases: new[]
            {
                "fdsa",
                "drept",
                "stiinte administrative",
                "științe administrative",
                "administratie publica",
                "administrație publică",
                "law",
                "administrative sciences",
                "public administration"
            });

        AddFacultyAdminGroup(
            list,
            facultyShort: "FEAA",
            facultyFull: "Economie, Administrație și Afaceri",
            buildingId: "H",
            preferredEntranceId: "H_MAIN",
            aliases: new[]
            {
                "feaa",
                "economie",
                "administratie si afaceri",
                "administrație și afaceri",
                "contabilitate",
                "marketing",
                "afaceri",
                "economics",
                "business",
                "accounting"
            });

        AddFacultyAdminGroup(
            list,
            facultyShort: "FIA",
            facultyFull: "Inginerie Alimentară",
            buildingId: "E",
            preferredEntranceId: "E_MAIN",
            aliases: new[]
            {
                "fia",
                "inginerie alimentara",
                "inginerie alimentară",
                "alimentara",
                "alimentară",
                "food engineering",
                "food science"
            });

        AddFacultyAdminGroup(
            list,
            facultyShort: "FIMAR",
            facultyFull: "Inginerie Mecanică, Autovehicule și Robotică",
            buildingId: "B",
            preferredEntranceId: "B_MAIN",
            aliases: new[]
            {
                "fim",
                "fimar",
                "inginerie mecanica",
                "inginerie mecanică",
                "autovehicule",
                "robotica",
                "robotică",
                "mecanica",
                "mecanică",
                "mechanical engineering",
                "vehicles",
                "automotive",
                "robotics"
            });

        AddFacultyAdminGroup(
            list,
            facultyShort: "FLSC",
            facultyFull: "Litere și Științe ale Comunicării",
            buildingId: "A",
            preferredEntranceId: "A_MAIN",
            aliases: new[]
            {
                "flsc",
                "litere",
                "stiinte ale comunicarii",
                "științe ale comunicării",
                "comunicare",
                "jurnalism",
                "romana",
                "română",
                "letters",
                "communication sciences",
                "communication",
                "journalism",
                "romanian"
            });

        AddFacultyAdminGroup(
            list,
            facultyShort: "FMSB",
            facultyFull: "Medicină și Științe Biologice",
            buildingId: "E",
            preferredEntranceId: "E_MAIN",
            aliases: new[]
            {
                "fmsb",
                "medicina",
                "medicină",
                "stiinte biologice",
                "științe biologice",
                "biologie",
                "nutritie",
                "nutriție",
                "medicine",
                "biological sciences",
                "biology",
                "nutrition"
            });

        AddFacultyAdminGroup(
            list,
            facultyShort: "Silvicultură",
            facultyFull: "Silvicultură",
            buildingId: "E",
            preferredEntranceId: "E_MAIN",
            aliases: new[]
            {
                "silvicultura",
                "silvicultură",
                "paduri",
                "păduri",
                "forestier",
                "forestry",
                "forest",
                "forests"
            });

        AddFacultyAdminGroup(
            list,
            facultyShort: "FPSE",
            facultyFull: "Psihologie și Științe ale Educației",
            buildingId: "P",
            preferredEntranceId: "P_MAIN",
            aliases: new[]
            {
                "fpse",
                "fse",
                "psihologie",
                "stiinte ale educatiei",
                "științe ale educației",
                "educatie",
                "educație",
                "pedagogie",
                "psychology",
                "education sciences",
                "education",
                "pedagogy"
            });

        return list.ToArray();
    }


    static void AddBuildingEntries(List<SearchLocationData> list)
    {
        AddBuilding(list, "A", "A_MAIN");
        AddBuilding(list, "B", "B_MAIN");
        AddBuilding(list, "C", "C_MAIN");
        AddBuilding(list, "CH", "CH_MAIN");
        AddBuilding(list, "D", "D_MAIN");
        AddBuilding(list, "E", "E_MAIN");
        AddBuilding(list, "F", "F_MAIN");
        AddBuilding(list, "H", "H_MAIN");
        AddBuilding(list, "J", "J_MAIN");
        AddBuilding(list, "K", "K_MAIN");
        AddBuilding(list, "P", "P_MAIN");
        AddBuilding(list, "PB", "PB_MAIN");
        AddBuilding(list, "L", "L_MAIN");
        AddNamed(list, "Cămin C1", "C1", "C1_MAIN", new[] { "camin c1", "cămin c1", "dorm c1", "dormitory c1", "student dormitory c1" });
        AddNamed(list, "Cămin C2", "C2", "C2_MAIN", new[] { "camin c2", "cămin c2", "dorm c2", "dormitory c2", "student dormitory c2" });
        AddNamed(list, "Cămin C4", "C4", "C4_MAIN", new[] { "camin c4", "cămin c4", "dorm c4", "dormitory c4", "student dormitory c4" });
        AddNamed(list, "Cămin C5", "N", "N_MAIN", new[] { "camin c5", "cămin c5", "dorm c5", "dormitory c5", "student dormitory c5", "building n", "corp n" });
    }

    static void AddBuilding(List<SearchLocationData> list, string buildingId, string preferredEntranceId)
    {
        string lower = buildingId.ToLowerInvariant();
        AddNamed(list,
            displayLabel: $"Corp {buildingId}",
            buildingId: buildingId,
            preferredEntranceId: preferredEntranceId,
            aliases: new[]
            {
                $"corp {lower}",
                $"corpul {lower}",
                $"building {lower}",
                $"block {lower}",
                $"usv building {lower}"
            });
    }

    static string[] EnglishPrefixesFor(string prefixForFacultyAliases)
    {
        if (string.IsNullOrWhiteSpace(prefixForFacultyAliases))
            return Array.Empty<string>();

        string p = prefixForFacultyAliases.Trim().ToLowerInvariant();

        if (p.StartsWith("secretariat"))
            return new[] { "secretariat ", "faculty office ", "student office ", "office " };

        if (p.StartsWith("decanat"))
            return new[] { "dean office ", "dean's office ", "deans office ", "deanery " };

        if (p.StartsWith("admitere"))
            return new[] { "admission ", "admissions ", "admissions office ", "enrollment ", "application office " };

        return Array.Empty<string>();
    }

    static void AddFacultyAdminGroup(
        List<SearchLocationData> list,
        string facultyShort,
        string facultyFull,
        string buildingId,
        string preferredEntranceId,
        string[] aliases)
    {
        string shortLower = facultyShort.ToLowerInvariant();

        AddNamed(list,
            displayLabel: $"Secretariat {facultyShort}, Corp {buildingId}",
            buildingId: buildingId,
            preferredEntranceId: preferredEntranceId,
            aliases: BuildAliases(
                new[]
                {
                    $"secretariat {facultyShort}",
                    $"secretariatul {facultyShort}",
                    $"secretariat {facultyFull}",
                    $"secretariatul {facultyFull}",
                    $"secretariat facultatea {facultyFull}",
                    $"secretariat corp {buildingId}",
                    $"secretariat {shortLower}",
                    $"faculty office {facultyShort}",
                    $"student office {facultyShort}",
                    $"office {facultyShort}"
                },
                aliases,
                "secretariat "
            ));

        AddNamed(list,
            displayLabel: $"Decanat {facultyShort}, Corp {buildingId}",
            buildingId: buildingId,
            preferredEntranceId: preferredEntranceId,
            aliases: BuildAliases(
                new[]
                {
                    $"decanat {facultyShort}",
                    $"decanatul {facultyShort}",
                    $"decanat {facultyFull}",
                    $"decanatul {facultyFull}",
                    $"decanat facultatea {facultyFull}",
                    $"decanat corp {buildingId}",
                    $"decanat {shortLower}",
                    $"dean office {facultyShort}",
                    $"dean's office {facultyShort}",
                    $"deanery {facultyShort}"
                },
                aliases,
                "decanat "
            ));

        AddNamed(list,
            displayLabel: $"Admitere {facultyShort}, Corp {buildingId}",
            buildingId: buildingId,
            preferredEntranceId: preferredEntranceId,
            aliases: BuildAliases(
                new[]
                {
                    $"admitere {facultyShort}",
                    $"admiterea {facultyShort}",
                    $"admitere {facultyFull}",
                    $"admiterea {facultyFull}",
                    $"admitere facultatea {facultyFull}",
                    $"admitere corp {buildingId}",
                    $"admitere {shortLower}",
                    $"admission {facultyShort}",
                    $"admissions {facultyShort}",
                    $"admissions office {facultyShort}",
                    $"enrollment {facultyShort}"
                },
                aliases,
                "admitere "
            ));
    }

    static string[] BuildAliases(string[] baseAliases, string[] facultyAliases, string prefixForFacultyAliases)
    {
        var result = new List<string>();

        if (baseAliases != null)
        {
            foreach (var item in baseAliases)
            {
                if (!string.IsNullOrWhiteSpace(item))
                    result.Add(item.Trim());
            }
        }

        if (facultyAliases != null)
        {
            foreach (var item in facultyAliases)
            {
                if (string.IsNullOrWhiteSpace(item))
                    continue;

                string clean = item.Trim();
                result.Add(clean);
                result.Add(prefixForFacultyAliases + clean);

                foreach (var englishPrefix in EnglishPrefixesFor(prefixForFacultyAliases))
                    result.Add(englishPrefix + clean);
            }
        }

        return result
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    static void AddRoomsFromText(
        List<SearchLocationData> list,
        string buildingId,
        string preferredEntranceId,
        string rawRooms)
    {
        if (string.IsNullOrWhiteSpace(rawRooms))
            return;

        var rooms = rawRooms
            .Split(new[] { '\r', '\n', ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x));

        foreach (var roomCode in rooms)
            AddRoom(list, buildingId, preferredEntranceId, roomCode);
    }

    static void AddRoom(
        List<SearchLocationData> list,
        string buildingId,
        string preferredEntranceId,
        string roomCode)
    {
        string cleanCode = roomCode.Trim();
        string digitsOnly = ExtractDigits(cleanCode);

        var aliases = new List<string>
        {
            cleanCode.ToLowerInvariant(),
            $"sala {cleanCode.ToLowerInvariant()}",
            $"room {cleanCode.ToLowerInvariant()}",
            $"classroom {cleanCode.ToLowerInvariant()}",
            $"corp {buildingId.ToLowerInvariant()} {cleanCode.ToLowerInvariant()}",
            $"building {buildingId.ToLowerInvariant()} {cleanCode.ToLowerInvariant()}",
        };

        if (!string.IsNullOrWhiteSpace(digitsOnly))
            aliases.Add(digitsOnly);

        list.Add(new SearchLocationData
        {
            displayLabel = $"Sala {cleanCode}, Corp {buildingId}",
            buildingId = buildingId,
            preferredEntranceId = preferredEntranceId,
            aliases = aliases.Distinct().ToArray()
        });
    }

    static void AddNamed(
        List<SearchLocationData> list,
        string displayLabel,
        string buildingId,
        string preferredEntranceId,
        string[] aliases)
    {
        list.Add(new SearchLocationData
        {
            displayLabel = displayLabel,
            buildingId = buildingId,
            preferredEntranceId = preferredEntranceId,
            aliases = aliases ?? Array.Empty<string>()
        });
    }

    static string ExtractDigits(string s)
    {
        return new string(s.Where(char.IsDigit).ToArray());
    }
}