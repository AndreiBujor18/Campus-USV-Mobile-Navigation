public static class ARTexts
{
    static bool En => AppLanguagePreference.IsEnglish;

    public static string MainEntrance => En ? "Main entrance" : "Intrare principală";

    public static string NoDestinationLong =>
        En
            ? "No destination selected.\nChoose a location from the map or the AI assistant to start AR navigation."
            : "Nu există nicio destinație selectată.\nAlege o locație din hartă sau din asistentul AI pentru a porni navigația AR.";

    public static string SelectDestinationForNavigation =>
        En ? "Select a destination for navigation." : "Selectează o destinație pentru navigare.";

    public static string NoDestinationSelected =>
        En ? "No destination selected" : "Nicio destinație selectată";

    public static string ChooseLocationMapOrAI =>
        En ? "Choose a location from the map or the AI assistant." : "Alege o locație din hartă sau din asistentul AI.";

    public static string FollowRoute =>
        En ? "Follow the route" : "Urmează traseul";

    public static string LastSegment =>
        En ? "Final segment" : "Ultimul segment";

    public static string Arrived =>
        En ? "You have arrived at the destination" : "Ai ajuns la destinație";

    public static string SearchingGps =>
        En ? "Searching for GPS location..." : "Se caută locația GPS...";

    public static string LowGpsAccuracy(float meters) =>
        En ? $"Low GPS accuracy ({meters:F0} m)" : $"Precizie GPS redusă ({meters:F0} m)";

    public static string ApproachingDestination =>
        En ? "You are approaching the destination" : "Te apropii de destinație";

    public static string FollowArrow =>
        En ? "Follow the arrow direction" : "Urmează direcția săgeții";

    public static string InitializingAR =>
        En ? "Initializing AR..." : "Inițializare AR...";

    public static string ArrivedDebug =>
        En ? "\nArrived!" : "\nAi ajuns!";

    public static string ARPermissionsRequired =>
        En
            ? "AR navigation requires access to the camera and location."
            : "Pentru navigația AR, aplicația are nevoie de acces la cameră și locație.";

    public static string ARPermissionsDenied =>
        En
            ? "Camera and location permissions were denied. You can enable them from the app settings."
            : "Permisiunile pentru cameră și locație au fost refuzate. Le poți activa din setările aplicației.";
}
