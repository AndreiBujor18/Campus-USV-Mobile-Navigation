public static class CampusSmallTalkAndDomainGuard
{
    public static bool TryResolve(string userQuery, out string assistantMessage)
    {
        assistantMessage = string.Empty;

        string q = Normalize(userQuery);
        if (string.IsNullOrWhiteSpace(q))
            return false;

        bool english = AppLanguagePreference.IsEnglish || LooksEnglish(q);

        if (LooksLikeGreeting(q))
        {
            assistantMessage = english
                ? "Hi! How can I help you?"
                : "Salut! Cu ce te pot ajuta?";
            return true;
        }

        if (LooksLikeInformalHowAreYou(q))
        {
            assistantMessage = english
                ? "I'm here and ready to help with campus locations, routes, schedules or navigation."
                : "Sunt aici și te pot ajuta cu locații din campus, trasee, program sau navigare.";
            return true;
        }

        if (LooksLikeCapabilitiesQuestion(q))
        {
            assistantMessage = english
                ? "I can help you find campus locations, show them on the map, start navigation, and check available schedule or event information for supported places."
                : "Pot să te ajut să găsești locații din campus, să le afișez pe hartă, să pornesc navigația și să verific programul sau evenimentele disponibile pentru locațiile suportate.";
            return true;
        }

        if (LooksLikeThanks(q))
        {
            assistantMessage = english
                ? "You're welcome!"
                : "Cu drag!";
            return true;
        }

        if (LooksLikeGoodbye(q))
        {
            assistantMessage = english
                ? "Goodbye! You can come back anytime if you need help with the campus."
                : "La revedere! Poți reveni oricând dacă ai nevoie de ajutor în campus.";
            return true;
        }

        if (LooksObviouslyOutOfDomain(q) && !LooksCampusRelated(q))
        {
            assistantMessage = english
                ? "I can only help with things related to the USV campus, such as locations, schedules, events and navigation."
                : "Te pot ajuta doar cu lucruri legate de campusul USV, cum ar fi locații, program, evenimente și navigație.";
            return true;
        }

        return false;
    }

    static bool LooksEnglish(string q)
    {
        return ContainsAny(q,
            "where", "what", "when", "how", "show me", "take me", "navigate", "building",
            "library", "schedule", "open", "close", "events", "admission", "dean", "office",
            "hello", "hi", "hey", "thanks", "thank you", "bye", "goodbye");
    }

    static bool LooksLikeGreeting(string q)
    {
        if (EqualsAny(q,
            "salut", "salut!", "salutare", "salutare!",
            "buna", "buna!", "bună", "bună!",
            "buna ziua", "bună ziua",
            "buna seara", "bună seara",
            "buna dimineata", "bună dimineața",
            "neata", "neața",
            "hei", "hei!",
            "hello", "hello!",
            "hi", "hi!",
            "hey", "hey!",
            "good morning", "good afternoon", "good evening"
        ))
            return true;

        return q.StartsWith("salut ") ||
               q.StartsWith("buna ") ||
               q.StartsWith("bună ") ||
               q.StartsWith("hello ") ||
               q.StartsWith("hi ") ||
               q.StartsWith("hey ");
    }

    static bool LooksLikeInformalHowAreYou(string q)
    {
        if (EqualsAny(q,
            "ce faci", "ce faci?",
            "ce mai faci", "ce mai faci?",
            "cum esti", "cum ești", "cum esti?", "cum ești?",
            "ce faci boss", "ce faci bro", "ce faci frate",
            "how are you", "how are you?",
            "what are you doing", "what are you doing?",
            "what's up", "whats up", "sup"))
            return true;

        return q.StartsWith("ce faci ") ||
               q.StartsWith("ce mai faci ") ||
               q.StartsWith("how are you ") ||
               q.StartsWith("what are you doing ") ||
               q.StartsWith("whats up ") ||
               q.StartsWith("what's up ");
    }

    static bool LooksLikeCapabilitiesQuestion(string q)
    {
        return EqualsAny(q,
            "ce poti face", "ce poti face?", "ce poți face", "ce poți face?",
            "ce stii sa faci", "ce stii sa faci?", "ce știi să faci", "ce știi să faci?",
            "cu ce ma poti ajuta", "cu ce ma poti ajuta?", "cu ce mă poți ajuta", "cu ce mă poți ajuta?",
            "cum ma poti ajuta", "cum ma poti ajuta?", "cum mă poți ajuta", "cum mă poți ajuta?",
            "ajutor", "help",
            "what can you do", "what can you do?",
            "how can you help me", "how can you help me?",
            "what can you help me with", "what can you help me with?"
        );
    }

    static bool LooksLikeThanks(string q)
    {
        return ContainsAny(q,
            "multumesc", "mulțumesc",
            "mersi", "merci",
            "ms",
            "saru mana", "sarut mana", "sărut mâna",
            "thanks", "thank you", "thank u", "thx"
        );
    }

    static bool LooksLikeGoodbye(string q)
    {
        return EqualsAny(q,
            "pa", "pa!", "la revedere", "la revedere!", "ne vedem", "ne mai auzim",
            "bye", "bye!", "goodbye", "goodbye!", "see you", "see you later"
        );
    }

    static bool LooksCampusRelated(string q)
    {
        return ContainsAny(q,
            "campus", "usv",
            "corp", "cladire", "clădire", "building", "block",
            "sala", "sală", "room", "hall", "amphitheatre", "amphitheater",
            "bibliotec", "library",
            "auditorium", "joseph schmidt", "aula",
            "amf", "observator", "observatory",
            "bazin", "natatie", "natație", "complex natatie", "complex natație", "piscina", "piscină", "pool", "swimming",
            "camin", "cămin", "dorm", "dormitory", "student dormitory",
            "restaurant", "cantina", "cantină", "canteen", "cafeteria",
            "harta", "hartă", "map", "navig", "navigation", "route",
            "destinatie", "destinație", "destination", "locatie", "locație", "location",
            "program", "orar", "schedule", "deschis", "inchis", "închis", "open", "close", "closed",
            "eveniment", "event", "events",
            "parc", "parcul", "parcul universitatii", "parcul universității", "park", "university park",
            "secretariat", "secretariatul", "faculty office", "student office",
            "decanat", "decanatul", "decan", "dean", "dean office", "deanery",
            "admitere", "admiterea", "inscriere", "înscriere", "inscrieri", "înscrieri", "admission", "admissions", "enrollment",
            "facultate", "facultatea", "faculty",
            "fiesc", "fdsa", "feaa", "fia", "fim", "fimar", "flsc", "fmsb", "fpse", "fse",
            "calculatoare", "computer science", "computers", "cti",
            "automatica", "automatică", "automation",
            "electronica", "electronică", "electronics",
            "inginerie", "engineering", "electrical engineering",
            "drept", "law", "economie", "economics", "litere", "letters", "communication",
            "medicina", "medicină", "medicine", "biology", "biological sciences",
            "silvicultura", "silvicultură", "forestry",
            "psihologie", "psychology", "pedagogy", "education", "pedagogie"
        );
    }

    static bool LooksObviouslyOutOfDomain(string q)
    {
        return ContainsAny(q,
            "reteta", "retetă", "placinta", "plăcintă", "prajitura", "prăjitură", "supa", "supă", "mancare", "mâncare",
            "vremea", "meteo", "recipe", "weather",
            "capitala", "capital", "istorie", "history", "politica", "politics", "alegeri", "election",
            "bitcoin", "crypto", "meci", "fotbal", "football", "champions league",
            "film", "movie", "serial", "netflix", "joc", "game", "banc", "gluma", "glumă", "joke",
            "traducere", "tradu", "translate", "python", "java", "c++", "sql", "algoritm", "algorithm", "programare", "programming"
        );
    }

    static bool ContainsAny(string haystack, params string[] needles)
    {
        if (string.IsNullOrWhiteSpace(haystack) || needles == null || needles.Length == 0)
            return false;

        for (int i = 0; i < needles.Length; i++)
        {
            string needle = Normalize(needles[i]);
            if (!string.IsNullOrWhiteSpace(needle) && haystack.Contains(needle))
                return true;
        }

        return false;
    }

    static bool EqualsAny(string value, params string[] candidates)
    {
        if (string.IsNullOrWhiteSpace(value) || candidates == null || candidates.Length == 0)
            return false;

        string normalized = Normalize(value);

        for (int i = 0; i < candidates.Length; i++)
        {
            if (normalized == Normalize(candidates[i]))
                return true;
        }

        return false;
    }

    static string Normalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        string s = value.Trim().ToLowerInvariant();
        s = s.Replace("ă", "a").Replace("â", "a").Replace("î", "i");
        s = s.Replace("ș", "s").Replace("ş", "s");
        s = s.Replace("ț", "t").Replace("ţ", "t");
        return s;
    }
}
