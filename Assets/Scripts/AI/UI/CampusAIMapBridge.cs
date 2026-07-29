using System.Collections;
using System.Reflection;
using UnityEngine;

public class CampusAIMapBridge : MonoBehaviour
{
    static CampusAIMapBridge instance;
    bool applyInProgress;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (CampusAIPendingActionStore.HasPending)
            StartCoroutine(ApplyPendingRoutine());
    }

    public static bool TryApplyPendingAction()
    {
        if (instance == null)
        {
            //Debug.LogWarning("[CampusAIMapBridge] Nu există instanță activă în scenă.");
            return false;
        }

        if (!CampusAIPendingActionStore.HasPending)
        {
            //Debug.Log("[CampusAIMapBridge] Nu există pending action.");
            return false;
        }

        instance.StartCoroutine(instance.ApplyPendingRoutine());
        return true;
    }

    IEnumerator ApplyPendingRoutine()
    {
        if (applyInProgress)
            yield break;

        applyInProgress = true;

        yield return null;

        if (!CampusAIPendingActionStore.HasPending)
        {
            applyInProgress = false;
            yield break;
        }

        var pending = CampusAIPendingActionStore.Pending;
        if (pending == null)
        {
            applyInProgress = false;
            yield break;
        }

        Map2DController controller = FindFirstObjectByType<Map2DController>();
        if (controller == null)
        {
            Debug.LogWarning("[CampusAIMapBridge] Nu am găsit Map2DController în Harta2D.");
            applyInProgress = false;
            yield break;
        }

        SearchLocationData[] locations = SearchLocationsDatabase.Build();
        SearchLocationData match = FindMatchingLocation(locations, pending.destinationLabel);

        if (match != null)
        {
            controller.SelectSearchLocation(match);
            //Debug.Log($"[CampusAIMapBridge] SelectSearchLocation -> '{match.displayLabel}'");

            if (pending.actionType == CampusAIActionType.StartNavigation)
            {
                yield return null;
                InvokePrivateNavigateToAR(controller);
            }

            CampusAIPendingActionStore.Clear();
            applyInProgress = false;
            yield break;
        }

        // FALLBACK: dacă nu există SearchLocationData exact, încercăm să selectăm direct clădirea
        BuildingHotspot hotspot = FindMatchingHotspot(controller, pending.destinationLabel);

        if (hotspot != null)
        {
            controller.SelectBuilding(hotspot);
            //Debug.Log($"[CampusAIMapBridge] SelectBuilding fallback -> '{hotspot.DisplayName}'");

            if (pending.actionType == CampusAIActionType.StartNavigation)
            {
                yield return null;

                MapEntranceMarker entrance = FindBestSpawnedEntranceForHotspot(hotspot);
                if (entrance != null)
                {
                    controller.SelectEntrance(entrance);
                    yield return null;
                    InvokePrivateNavigateToAR(controller);
                }
                else
                {
                    Debug.LogWarning($"[CampusAIMapBridge] Nu am găsit nicio intrare pentru '{hotspot.DisplayName}'.");
                }
            }

            CampusAIPendingActionStore.Clear();
            applyInProgress = false;
            yield break;
        }

        Debug.LogWarning($"[CampusAIMapBridge] Nu am găsit nici SearchLocationData, nici BuildingHotspot pentru '{pending.destinationLabel}'.");
        CampusAIPendingActionStore.Clear();
        applyInProgress = false;
    }

    SearchLocationData FindMatchingLocation(SearchLocationData[] locations, string destinationLabel)
    {
        if (locations == null || locations.Length == 0 || string.IsNullOrWhiteSpace(destinationLabel))
            return null;

        string wanted = CampusEntity.Normalize(destinationLabel);

        foreach (var item in locations)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.displayLabel))
                continue;

            if (CampusEntity.Normalize(item.displayLabel) == wanted)
                return item;
        }

        foreach (var item in locations)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.displayLabel))
                continue;

            string label = CampusEntity.Normalize(item.displayLabel);
            if (label.StartsWith(wanted) || wanted.StartsWith(label))
                return item;
        }

        return null;
    }

    BuildingHotspot FindMatchingHotspot(Map2DController controller, string destinationLabel)
    {
        if (controller == null || string.IsNullOrWhiteSpace(destinationLabel))
            return null;

        string wanted = CampusEntity.Normalize(destinationLabel);
        string buildingToken = ExtractBuildingToken(wanted);

        BuildingHotspot[] hotspots = FindObjectsByType<BuildingHotspot>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        if (hotspots == null || hotspots.Length == 0)
            return null;

        // 1. Match exact pe numele afișat
        foreach (var hotspot in hotspots)
        {
            if (hotspot == null)
                continue;

            string display = CampusEntity.Normalize(hotspot.DisplayName);
            if (display == wanted)
                return hotspot;
        }

        // 2. Dacă avem "corp E" / "corpul E", match exact pe BuildingId
        if (!string.IsNullOrWhiteSpace(buildingToken))
        {
            foreach (var hotspot in hotspots)
            {
                if (hotspot == null)
                    continue;

                string buildingId = CampusEntity.Normalize(hotspot.BuildingId);
                if (buildingId == buildingToken)
                    return hotspot;
            }
        }

        // 3. Fallback mai sigur doar pe nume complete, nu pe litere
        foreach (var hotspot in hotspots)
        {
            if (hotspot == null)
                continue;

            string display = CampusEntity.Normalize(hotspot.DisplayName);

            if (!string.IsNullOrWhiteSpace(display) &&
                display.Length >= 4 &&
                (display.StartsWith(wanted) || wanted.StartsWith(display)))
            {
                return hotspot;
            }
        }

        return null;
    }

    string ExtractBuildingToken(string wanted)
    {
        if (string.IsNullOrWhiteSpace(wanted))
            return string.Empty;

        if (wanted.StartsWith("corpul "))
            return wanted.Substring("corpul ".Length).Trim();

        if (wanted.StartsWith("corp "))
            return wanted.Substring("corp ".Length).Trim();

        if (wanted.StartsWith("caminul "))
            return wanted.Substring("caminul ".Length).Trim();

        if (wanted.StartsWith("căminul "))
            return wanted.Substring("căminul ".Length).Trim();

        return string.Empty;
    }

    void InvokePrivateNavigateToAR(Map2DController controller)
    {
        if (controller == null)
            return;

        MethodInfo method = typeof(Map2DController).GetMethod(
            "OnNavigateToAR",
            BindingFlags.Instance | BindingFlags.NonPublic
        );

        if (method == null)
        {
            Debug.LogWarning("[CampusAIMapBridge] Nu am găsit metoda privată OnNavigateToAR().");
            return;
        }

        method.Invoke(controller, null);
        //Debug.Log("[CampusAIMapBridge] A fost invocat fluxul OnNavigateToAR() prin reflection.");
    }

    MapEntranceMarker FindBestSpawnedEntranceForHotspot(BuildingHotspot hotspot)
    {
        if (hotspot == null || hotspot.Entrances == null || hotspot.Entrances.Length == 0)
            return null;

        // 1. Preferăm intrarea MAIN
        foreach (var entranceData in hotspot.Entrances)
        {
            if (entranceData == null || string.IsNullOrWhiteSpace(entranceData.id))
                continue;

            if (entranceData.id.EndsWith("_MAIN"))
            {
                MapEntranceMarker marker = FindSpawnedEntranceMarkerById(entranceData.id);
                if (marker != null)
                    return marker;
            }
        }

        // 2. Altfel, prima intrare validă
        foreach (var entranceData in hotspot.Entrances)
        {
            if (entranceData == null || string.IsNullOrWhiteSpace(entranceData.id))
                continue;

            MapEntranceMarker marker = FindSpawnedEntranceMarkerById(entranceData.id);
            if (marker != null)
                return marker;
        }

        return null;
    }

    MapEntranceMarker FindSpawnedEntranceMarkerById(string entranceId)
    {
        if (string.IsNullOrWhiteSpace(entranceId))
            return null;

        MapEntranceMarker[] markers = FindObjectsByType<MapEntranceMarker>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        foreach (var marker in markers)
        {
            if (marker == null || marker.data == null)
                continue;

            if (marker.data.id == entranceId)
                return marker;
        }

        return null;
    }
}