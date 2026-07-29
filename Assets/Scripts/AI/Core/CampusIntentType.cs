public enum CampusIntentType
{
    Unknown = 0,

    // utilizatorul caută o locație, dar nu e clar încă ce acțiune vrea
    FindLocation = 1,

    // utilizatorul vrea doar să o vadă pe hartă
    ShowOnMap = 2,

    // utilizatorul vrea să pornească navigația
    StartNavigation = 3,

    // utilizatorul întreabă ceva despre un loc
    AskAboutPlace = 4,

    // trebuie cerută clarificare
    ClarifyDestination = 5
}