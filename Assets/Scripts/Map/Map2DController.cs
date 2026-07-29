using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class Map2DController : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] RectTransform mapRect;
    [SerializeField] RectTransform hotspotsRoot;
    [SerializeField] RectTransform markersRoot;
    [SerializeField] MapEntranceMarker entranceMarkerPrefab;

    [Header("Bottom info")]
    [SerializeField] TMP_Text locationTitle;
    [SerializeField] TMP_Text locationDescription;

    [Header("Bottom info fade")]
    [SerializeField] CanvasGroup bottomInfoCanvasGroup;
    [SerializeField] bool fadeBottomInfoCard = true;
    [SerializeField] float bottomInfoFadeSpeed = 10f;
    [SerializeField, Range(0f, 1f)] float bottomInfoFadeStartAlpha = 0.15f;

    float bottomInfoTargetAlpha = 1f;

    [Header("Floating button")]
    [SerializeField] RectTransform floatingButtonRect;
    [SerializeField] Button floatingNavigateButton;

    [Header("Search Overlay")]
    [SerializeField] GameObject searchOverlay;
    [SerializeField] TMP_InputField searchInput;
    [SerializeField] RectTransform resultsContent;
    [SerializeField] SearchResultItem searchResultItemPrefab;
    [SerializeField] TMP_Text searchFooterText;

    [Header("No Results Text")]
    [SerializeField] TMP_Text noResultsText;

    [SerializeField] CanvasGroup floatingButtonCanvasGroup;

    [Header("Floating Button Smooth")]
    [SerializeField] float floatingMoveSpeed = 12f;
    [SerializeField] float floatingFadeSpeed = 10f;

    Vector2 floatingTargetPos;
    bool floatingVisible = false;

    [Header("Search Overlay Canvas Group")]
    [SerializeField] CanvasGroup searchOverlayCanvasGroup;

    [Header("Search Overlay Smooth")]
    [SerializeField] float searchFadeSpeed = 10f;

    bool searchOverlayVisible = false;

    [SerializeField] CanvasGroup resultsCanvasGroup;
    [SerializeField] float resultsFadeSpeed = 10f;

    bool resultsVisible = false;

    [Header("Search Data")]
    [SerializeField] SearchLocationData[] searchLocations;

    [SerializeField] float searchBackTypingGrace = 0.35f;
    float lastSearchInputFocusTime = -999f;

    [SerializeField] MapPanZoom mapPanZoom;

    [SerializeField] Button clearSearchButton;
    [SerializeField] CanvasGroup clearSearchButtonCanvasGroup;
    [SerializeField] float clearSearchFadeSpeed = 12f;

    bool clearSearchVisible = false;

    [SerializeField] RectTransform clearSearchButtonRect;
    [SerializeField] float clearSearchScaleLerpSpeed = 12f;
    float clearSearchTargetScale = 0.9f;

    BuildingHotspot currentBuilding;
    MapEntranceMarker currentEntrance;

    readonly List<MapEntranceMarker> spawnedEntrances = new();
    readonly List<SearchResultItem> spawnedSearchItems = new();

    BuildingHotspot[] allHotspots;
    readonly List<BuildingHotspot> uniqueBuildings = new();
    readonly Dictionary<string, BuildingHotspot> buildingById = new();

    string currentNavigationLabel = "Destinație";

    [SerializeField] MapRouteController routeController;

    [SerializeField] MapUserLocationTracker userLocationTracker;

    [Header("Nearest entrance selection")]
    [SerializeField] bool selectNearestEntranceWhenPossible = true;
    [SerializeField] bool selectNearestEntranceForSearchResults = true;
    [SerializeField] bool fallbackToPreferredEntranceWhenNoNearest = true;

    [Header("Graph-based entrance selection")]
    [SerializeField] bool selectEntranceByShortestGraphRoute = true;
    [SerializeField] bool fallbackToGeometricNearestEntrance = true;

    [SerializeField] bool debugNearestEntranceSelection = false;

    [Header("AR Permissions")]
    [SerializeField] ARPermissionGate arPermissionGate;


    void OnEnable()
    {
        AppLanguagePreference.OnChanged += HandleLanguageChanged;
    }

    void OnDisable()
    {
        AppLanguagePreference.OnChanged -= HandleLanguageChanged;
    }

    void HandleLanguageChanged(AppLanguage language)
    {
        RefreshLanguageTexts();
    }

    void Start()
    {
        allHotspots = hotspotsRoot.GetComponentsInChildren<BuildingHotspot>(true);
        BuildUniqueBuildings();

        searchLocations = SearchLocationsDatabase.Build();

        if (locationTitle != null)
            locationTitle.text = MapTexts.LocationTitleNone;

        if (locationDescription != null)
            locationDescription.text = MapTexts.SelectLocation;

        if (bottomInfoCanvasGroup != null)
        {
            bottomInfoCanvasGroup.alpha = 1f;
            bottomInfoCanvasGroup.interactable = true;
            bottomInfoCanvasGroup.blocksRaycasts = true;
            bottomInfoTargetAlpha = 1f;
        }

        if (floatingNavigateButton != null)
            floatingNavigateButton.onClick.AddListener(OnNavigateToAR);

        if (floatingButtonCanvasGroup != null)
        {
            floatingButtonCanvasGroup.alpha = 0f;
            floatingButtonCanvasGroup.interactable = false;
            floatingButtonCanvasGroup.blocksRaycasts = false;
        }

        if (floatingButtonRect != null)
            floatingTargetPos = floatingButtonRect.anchoredPosition;

        if (searchOverlay != null)
            searchOverlay.SetActive(true);

        if (searchOverlayCanvasGroup != null)
        {
            searchOverlayCanvasGroup.alpha = 0f;
            searchOverlayCanvasGroup.interactable = false;
            searchOverlayCanvasGroup.blocksRaycasts = false;
        }

        searchOverlayVisible = false;

        if (searchInput != null)
        {
            searchInput.onValueChanged.RemoveListener(OnSearchTextChanged);
            searchInput.onValueChanged.AddListener(OnSearchTextChanged);
        }

        SetSearchFooter(MapTexts.EnterLocation);

        if (noResultsText != null)
        {
            noResultsText.text = MapTexts.NoResultsFound;
            noResultsText.gameObject.SetActive(false);
        }

        if (resultsCanvasGroup != null)
        {
            resultsCanvasGroup.alpha = 1f;
            resultsCanvasGroup.interactable = true;
            resultsCanvasGroup.blocksRaycasts = true;
        }

        resultsVisible = true;

        if (clearSearchButton != null)
            clearSearchButton.onClick.AddListener(ClearSearchInput);

        if (clearSearchButtonCanvasGroup != null)
        {
            clearSearchButtonCanvasGroup.alpha = 0f;
            clearSearchButtonCanvasGroup.interactable = false;
            clearSearchButtonCanvasGroup.blocksRaycasts = false;
        }

        if (clearSearchButtonRect != null)
            clearSearchButtonRect.localScale = Vector3.one * 0.9f;

        UpdateClearSearchButtonState();
    }

    void BuildUniqueBuildings()
    {
        uniqueBuildings.Clear();
        buildingById.Clear();

        foreach (var hotspot in allHotspots)
        {
            if (hotspot == null) continue;
            if (buildingById.ContainsKey(hotspot.BuildingId)) continue;

            uniqueBuildings.Add(hotspot);
            buildingById.Add(hotspot.BuildingId, hotspot);
        }
    }

    public void OpenSearchOverlayFromButton()
    {
        if (searchOverlay == null) return;
        if (IsSearchOverlayOpen()) return;

        OpenSearchOverlay();
    }

    public void OpenSearchOverlay()
    {
        if (searchOverlay == null) return;

        searchOverlayVisible = true;

        if (searchInput != null)
        {
            searchInput.SetTextWithoutNotify("");
            RefreshSearchResults("");
            UpdateClearSearchButtonState();
            searchInput.ActivateInputField();
            searchInput.Select();
        }

        SetSearchFooter(MapTexts.EnterLocation);
    }

    public void CloseSearchOverlay()
    {
        searchOverlayVisible = false;
        resultsVisible = false;

        if (searchInput != null)
            searchInput.DeactivateInputField();

        ClearSearchResults();
        UpdateClearSearchButtonState();
    }

    void OnSearchTextChanged(string rawQuery)
    {
        RefreshSearchResults(rawQuery);
        UpdateClearSearchButtonState();
    }

    void RefreshSearchResults(string rawQuery)
    {
        ClearSearchResults();

        string query = Normalize(rawQuery);

        if (noResultsText != null)
            noResultsText.gameObject.SetActive(false);

        resultsVisible = false;

        if (string.IsNullOrWhiteSpace(query))
        {
            if (noResultsText != null)
                noResultsText.gameObject.SetActive(false);

            SetSearchFooter(MapTexts.EnterLocation);
            resultsVisible = true;
            return;
        }

        List<SearchLocationData> matches = FindMatches(query);
        matches = DeduplicateMatches(matches);

        if (matches.Count == 0)
        {
            if (noResultsText != null)
                noResultsText.gameObject.SetActive(true);

            SetSearchFooter(MapTexts.NoResults);
            resultsVisible = true;
            return;
        }

        SetSearchFooter(MapTexts.SelectLocation);
        resultsVisible = true;

        foreach (var result in matches)
        {
            SearchResultItem item = Instantiate(searchResultItemPrefab, resultsContent);
            item.name = $"SearchResult_{result.displayLabel}";
            item.Setup(result, this);
            spawnedSearchItems.Add(item);
        }
    }

    void ClearSearchResults()
    {
        foreach (var item in spawnedSearchItems)
        {
            if (item != null)
                Destroy(item.gameObject);
        }

        spawnedSearchItems.Clear();

        if (noResultsText != null)
            noResultsText.gameObject.SetActive(false);

        resultsVisible = false;
    }

    void SetSearchFooter(string text)
    {
        if (searchFooterText != null)
            searchFooterText.text = text;
    }

    void UpdateLocationInfo(string rawTitle, string rawDescription, string buildingId)
    {
        if (locationTitle != null)
            locationTitle.text = MapTexts.LocationTitle(MapTexts.LocationLabel(rawTitle));

        if (locationDescription != null)
            locationDescription.text = MapTexts.LocationDescription(rawDescription, buildingId, rawTitle);

        TriggerBottomInfoFade();
    }

    void RefreshLanguageTexts()
    {
        if (currentBuilding != null)
        {
            string title = !string.IsNullOrWhiteSpace(currentNavigationLabel)
                ? currentNavigationLabel
                : currentBuilding.DisplayName;

            UpdateLocationInfo(title, currentBuilding.Description, currentBuilding.BuildingId);
        }
        else
        {
            if (locationTitle != null)
                locationTitle.text = MapTexts.LocationTitleNone;

            if (locationDescription != null)
                locationDescription.text = MapTexts.SelectLocation;
        }

        if (noResultsText != null)
            noResultsText.text = MapTexts.NoResultsFound;

        if (searchOverlayVisible)
        {
            string query = searchInput != null ? searchInput.text : string.Empty;
            RefreshSearchResults(query);
        }
        else
        {
            SetSearchFooter(MapTexts.EnterLocation);
        }
    }

    List<SearchLocationData> FindMatches(string query)
    {
        List<SearchLocationData> exact = new();
        List<SearchLocationData> starts = new();
        List<SearchLocationData> contains = new();

        if (searchLocations == null) return exact;

        foreach (var location in searchLocations)
        {
            if (location == null) continue;

            MatchType match = GetMatchType(location, query);

            switch (match)
            {
                case MatchType.Exact:
                    exact.Add(location);
                    break;
                case MatchType.StartsWith:
                    starts.Add(location);
                    break;
                case MatchType.Contains:
                    contains.Add(location);
                    break;
            }
        }

        List<SearchLocationData> result = new();
        result.AddRange(exact);
        result.AddRange(starts);
        result.AddRange(contains);
        return result;
    }

    enum MatchType
    {
        None,
        Contains,
        StartsWith,
        Exact
    }

    MatchType GetMatchType(SearchLocationData location, string query)
    {
        MatchType best = MatchType.None;

        best = Max(best, MatchString(location.displayLabel, query));
        best = Max(best, MatchString(location.buildingId, query));

        if (location.aliases != null)
        {
            foreach (var alias in location.aliases)
                best = Max(best, MatchString(alias, query));
        }

        return best;
    }

    MatchType MatchString(string raw, string query)
    {
        string s = Normalize(raw);
        if (string.IsNullOrWhiteSpace(s)) return MatchType.None;

        if (s == query) return MatchType.Exact;
        if (s.StartsWith(query)) return MatchType.StartsWith;
        if (s.Contains(query)) return MatchType.Contains;

        return MatchType.None;
    }

    MatchType Max(MatchType a, MatchType b)
    {
        return (MatchType)Mathf.Max((int)a, (int)b);
    }

    string Normalize(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return "";
        s = s.ToLowerInvariant().Trim();

        s = s.Replace("ă", "a")
             .Replace("â", "a")
             .Replace("î", "i")
             .Replace("ș", "s")
             .Replace("ş", "s")
             .Replace("ț", "t")
             .Replace("ţ", "t");

        return s;
    }

    public void SelectSearchLocation(SearchLocationData locationData)
    {
        if (locationData == null) return;
        if (!buildingById.TryGetValue(locationData.buildingId, out var hotspot)) return;

        CloseSearchOverlay();

        // Search results need custom entrance selection because some results have a
        // preferred entrance, but when the user position is available we can choose
        // the closest entrance automatically.
        SelectBuilding(hotspot, false);

        currentNavigationLabel = locationData.displayLabel;
        UpdateLocationInfo(currentNavigationLabel, hotspot.Description, hotspot.BuildingId);

        if (mapPanZoom != null)
            mapPanZoom.FocusOnRect(hotspot.GetComponent<RectTransform>(), 1.9f);

        SelectBestEntranceForSearchLocation(locationData);
    }

    void SelectBestEntranceForSearchLocation(SearchLocationData locationData)
    {
        MapEntranceMarker markerToSelect = null;

        if (selectNearestEntranceForSearchResults &&
            TryFindNearestSpawnedEntrance(out var nearestEntrance))
        {
            markerToSelect = nearestEntrance;
        }

        if (markerToSelect == null &&
            fallbackToPreferredEntranceWhenNoNearest &&
            locationData != null &&
            !string.IsNullOrWhiteSpace(locationData.preferredEntranceId))
        {
            markerToSelect = FindSpawnedEntranceById(locationData.preferredEntranceId);

            if (debugNearestEntranceSelection && markerToSelect != null)
                Debug.Log($"[Map2D] Fallback preferred entrance: {markerToSelect.data.id}");
        }

        if (markerToSelect == null && spawnedEntrances.Count == 1)
            markerToSelect = spawnedEntrances[0];

        if (markerToSelect != null)
            SelectEntrance(markerToSelect);
    }

    void SelectBestEntranceForCurrentBuilding()
    {
        MapEntranceMarker markerToSelect = null;

        if (selectNearestEntranceWhenPossible &&
            TryFindNearestSpawnedEntrance(out var nearestEntrance))
        {
            markerToSelect = nearestEntrance;
        }

        if (markerToSelect == null && spawnedEntrances.Count == 1)
            markerToSelect = spawnedEntrances[0];

        if (markerToSelect != null)
            SelectEntrance(markerToSelect);
    }

    bool TryFindNearestSpawnedEntrance(out MapEntranceMarker nearest)
    {
        nearest = null;

        if (selectEntranceByShortestGraphRoute &&
            TryFindBestSpawnedEntranceByGraphRoute(out nearest))
        {
            return true;
        }

        if (fallbackToGeometricNearestEntrance &&
            TryFindNearestSpawnedEntranceByStraightDistance(out nearest))
        {
            return true;
        }

        return false;
    }

    bool TryFindBestSpawnedEntranceByGraphRoute(out MapEntranceMarker bestEntrance)
    {
        bestEntrance = null;

        if (userLocationTracker == null || !userLocationTracker.HasFix)
            return false;

        if (routeController == null || routeController.Waypoints == null || routeController.Waypoints.Length == 0)
            return false;

        if (spawnedEntrances == null || spawnedEntrances.Count == 0)
            return false;

        Dictionary<string, MapWaypoint> waypointById = BuildWaypointIndex(routeController.Waypoints);
        if (waypointById.Count == 0)
            return false;

        Vector2 userMap01 = userLocationTracker.CurrentMap01;
        MapWaypoint startWaypoint = FindNearestWaypointForSelection(userMap01, waypointById.Values);
        if (startWaypoint == null)
            return false;

        bool accessibleOnly = AccessibleRoutePreference.IsEnabled();

        float bestCost = float.PositiveInfinity;
        bool bestUsedAccessible = false;

        foreach (var marker in spawnedEntrances)
        {
            if (marker == null || marker.data == null)
                continue;

            MapWaypoint goalWaypoint = ResolveEntranceAccessWaypoint(marker.data, waypointById);
            if (goalWaypoint == null)
                continue;

            bool usedAccessible = accessibleOnly;

            if (!TryComputeGraphRouteCost(startWaypoint.id, goalWaypoint.id, accessibleOnly, waypointById, out float graphCost))
            {
                // Same idea as MapRouteController: if an accessible route is not available,
                // evaluate the standard route so the app can still choose a usable entrance.
                if (accessibleOnly && TryComputeGraphRouteCost(startWaypoint.id, goalWaypoint.id, false, waypointById, out graphCost))
                {
                    usedAccessible = false;
                }
                else
                {
                    continue;
                }
            }

            float totalCost =
                Vector2.Distance(userMap01, startWaypoint.map01) +
                graphCost +
                Vector2.Distance(goalWaypoint.map01, marker.data.map01);

            if (totalCost < bestCost)
            {
                bestCost = totalCost;
                bestEntrance = marker;
                bestUsedAccessible = usedAccessible;
            }
        }

        if (debugNearestEntranceSelection && bestEntrance != null && bestEntrance.data != null)
        {
            string routeType = bestUsedAccessible ? "accessible graph route" : "standard graph route";
            Debug.Log(
                $"[Map2D] Best entrance by {routeType} for '{currentNavigationLabel}': " +
                $"{bestEntrance.data.id} (cost={bestCost:F4})"
            );
        }

        return bestEntrance != null;
    }

    Dictionary<string, MapWaypoint> BuildWaypointIndex(MapWaypoint[] waypoints)
    {
        Dictionary<string, MapWaypoint> result = new();

        if (waypoints == null)
            return result;

        foreach (var wp in waypoints)
        {
            if (wp == null) continue;
            if (string.IsNullOrWhiteSpace(wp.id)) continue;
            if (result.ContainsKey(wp.id)) continue;

            result.Add(wp.id, wp);
        }

        return result;
    }

    MapWaypoint ResolveEntranceAccessWaypoint(EntranceData entrance, Dictionary<string, MapWaypoint> waypointById)
    {
        if (entrance == null || waypointById == null || waypointById.Count == 0)
            return null;

        if (!string.IsNullOrWhiteSpace(entrance.accessWaypointId) &&
            waypointById.TryGetValue(entrance.accessWaypointId, out var forcedWaypoint))
        {
            return forcedWaypoint;
        }

        return FindNearestWaypointForSelection(entrance.map01, waypointById.Values);
    }

    MapWaypoint FindNearestWaypointForSelection(Vector2 map01, IEnumerable<MapWaypoint> waypoints)
    {
        MapWaypoint best = null;
        float bestDistance = float.PositiveInfinity;

        foreach (var wp in waypoints)
        {
            if (wp == null) continue;

            float distance = Vector2.Distance(map01, wp.map01);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = wp;
            }
        }

        return best;
    }

    bool TryComputeGraphRouteCost(
        string startId,
        string goalId,
        bool accessibleOnly,
        Dictionary<string, MapWaypoint> waypointById,
        out float cost)
    {
        cost = float.PositiveInfinity;

        if (string.IsNullOrWhiteSpace(startId) || string.IsNullOrWhiteSpace(goalId))
            return false;

        if (waypointById == null || !waypointById.ContainsKey(startId) || !waypointById.ContainsKey(goalId))
            return false;

        if (startId == goalId)
        {
            cost = 0f;
            return true;
        }

        Dictionary<string, float> dist = new();
        HashSet<string> visited = new();

        foreach (var kv in waypointById)
            dist[kv.Key] = float.PositiveInfinity;

        dist[startId] = 0f;

        while (true)
        {
            string current = null;
            float currentDist = float.PositiveInfinity;

            foreach (var kv in dist)
            {
                if (visited.Contains(kv.Key)) continue;

                if (kv.Value < currentDist)
                {
                    currentDist = kv.Value;
                    current = kv.Key;
                }
            }

            if (current == null)
                break;

            if (current == goalId)
            {
                cost = currentDist;
                return true;
            }

            visited.Add(current);

            MapWaypoint currentWaypoint = waypointById[current];
            if (currentWaypoint.neighbors == null)
                continue;

            foreach (string neighborId in currentWaypoint.neighbors)
            {
                if (string.IsNullOrWhiteSpace(neighborId)) continue;
                if (!waypointById.TryGetValue(neighborId, out var neighbor)) continue;

                if (accessibleOnly &&
                    neighborId != startId &&
                    neighborId != goalId &&
                    !neighbor.easyAccessible)
                {
                    continue;
                }

                float edgeCost = Vector2.Distance(currentWaypoint.map01, neighbor.map01);
                float alt = currentDist + edgeCost;

                if (alt < dist[neighborId])
                    dist[neighborId] = alt;
            }
        }

        if (!accessibleOnly)
        {
            // Keep behavior compatible with MapRouteController: for the standard route,
            // disconnected graph nodes still produce a direct fallback segment.
            cost = Vector2.Distance(waypointById[startId].map01, waypointById[goalId].map01);
            return true;
        }

        return false;
    }

    bool TryFindNearestSpawnedEntranceByStraightDistance(out MapEntranceMarker nearest)
    {
        nearest = null;

        if (userLocationTracker == null || !userLocationTracker.HasFix)
            return false;

        if (spawnedEntrances == null || spawnedEntrances.Count == 0)
            return false;

        Vector2 userMap01 = userLocationTracker.CurrentMap01;
        Vector2 userAnchored = Map01ToAnchored(userMap01);

        float bestDistance = float.MaxValue;

        foreach (var marker in spawnedEntrances)
        {
            if (marker == null || marker.data == null)
                continue;

            Vector2 entranceAnchored = Map01ToAnchored(marker.data.map01);
            float distance = Vector2.Distance(userAnchored, entranceAnchored);

            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearest = marker;
            }
        }

        if (debugNearestEntranceSelection && nearest != null && nearest.data != null)
        {
            Debug.Log(
                $"[Map2D] Fallback geometric nearest entrance for '{currentNavigationLabel}': " +
                $"{nearest.data.id} ({bestDistance:F1}px)"
            );
        }

        return nearest != null;
    }

    MapEntranceMarker FindSpawnedEntranceById(string entranceId)
    {
        foreach (var marker in spawnedEntrances)
        {
            if (marker == null || marker.data == null) continue;
            if (marker.data.id == entranceId)
                return marker;
        }

        return null;
    }

    public void SelectBuilding(BuildingHotspot hotspot)
    {
        SelectBuilding(hotspot, true);
    }

    void SelectBuilding(BuildingHotspot hotspot, bool autoSelectEntrance)
    {
        if (hotspot == null) return;

        if (currentBuilding != null)
            currentBuilding.SetSelected(false);

        currentBuilding = hotspot;
        currentBuilding.SetSelected(true);

        currentNavigationLabel = hotspot.DisplayName;

        UpdateLocationInfo(currentNavigationLabel, hotspot.Description, hotspot.BuildingId);

        HideFloatingButton();

        currentEntrance = null;

        ClearEntrances();
        if (routeController != null)
            routeController.ClearRoute();
        SpawnEntrances(hotspot.Entrances);

        if (autoSelectEntrance)
            SelectBestEntranceForCurrentBuilding();
    }

    void SpawnEntrances(EntranceData[] entrances)
    {
        if (entrances == null) return;

        foreach (var entrance in entrances)
        {
            MapEntranceMarker marker = Instantiate(entranceMarkerPrefab, markersRoot);
            marker.name = $"Entrance_{entrance.id}";
            marker.Init(entrance, this);

            RectTransform markerRect = marker.GetComponent<RectTransform>();
            PlaceMarker(markerRect, entrance.map01);

            spawnedEntrances.Add(marker);
        }
    }

    void ClearEntrances()
    {
        //if (routeController != null)
        //routeController.ClearRoute();

        foreach (var marker in spawnedEntrances)
        {
            if (marker != null)
                Destroy(marker.gameObject);
        }

        spawnedEntrances.Clear();
    }

    void PlaceMarker(RectTransform markerRect, Vector2 map01)
    {
        markerRect.anchorMin = markerRect.anchorMax = new Vector2(0.5f, 0.5f);
        markerRect.pivot = new Vector2(0.5f, 0.5f);
        markerRect.anchoredPosition = Map01ToAnchored(map01);
    }

    Vector2 Map01ToAnchored(Vector2 map01)
    {
        float x = (map01.x - 0.5f) * mapRect.rect.width;
        float y = (map01.y - 0.5f) * mapRect.rect.height;
        return new Vector2(x, y);
    }

    public void SelectEntrance(MapEntranceMarker marker)
    {
        if (currentEntrance != null)
            currentEntrance.SetSelected(false);

        currentEntrance = marker;
        currentEntrance.SetSelected(true);

        if (routeController != null && marker.data != null)
            routeController.SetDestination(marker.data.map01, marker.data.accessWaypointId);

        if (floatingButtonRect != null)
        {
            RectTransform markerRect = marker.GetComponent<RectTransform>();

            float offsetX = 0f;
            float offsetY = 6.65f;

            Vector2 targetPos = markerRect.anchoredPosition + new Vector2(offsetX, offsetY);
            ShowFloatingButtonAt(targetPos);
        }
    }

    void OnNavigateToAR()
    {
        if (currentEntrance == null || currentEntrance.data == null) return;

        //Debug.Log($"[Map2D] Going AR with label = '{currentNavigationLabel}'");
        //Debug.Log($"[Map2D] Lat/Lon = {currentEntrance.data.lat}, {currentEntrance.data.lon}");

        if (routeController != null && userLocationTracker != null && userLocationTracker.TryGetCalibrationSnapshot(out var snapshot))
        {
            RouteStore.SetRoute(routeController.CurrentPolyline, snapshot);
        }
        else
        {
            RouteStore.Clear();
        }

        DestinationStore.Set(
            currentEntrance.data.lat,
            currentEntrance.data.lon,
            MapTexts.LocationLabel(currentNavigationLabel)
        );

        if (arPermissionGate != null)
        {
            arPermissionGate.TryOpenAR();
        }
        else
        {
            Debug.LogError("[Map2DController] ARPermissionGate nu este legat în Inspector.");
        }
    }

    public void HandleBackButton()
    {
        if (searchOverlayVisible)
        {
            bool wasTypingRecently = (Time.unscaledTime - lastSearchInputFocusTime) < searchBackTypingGrace;

            if (searchInput != null && (searchInput.isFocused || wasTypingRecently))
            {
                searchInput.DeactivateInputField();
                EventSystem.current?.SetSelectedGameObject(null);
                return;
            }

            CloseSearchOverlay();
            return;
        }

        SceneManager.LoadScene("Home");
    }

    void TriggerBottomInfoFade()
    {
        if (!fadeBottomInfoCard) return;
        if (bottomInfoCanvasGroup == null) return;

        bottomInfoCanvasGroup.alpha = bottomInfoFadeStartAlpha;
        bottomInfoTargetAlpha = 1f;
        bottomInfoCanvasGroup.interactable = true;
        bottomInfoCanvasGroup.blocksRaycasts = true;
    }

    void UpdateBottomInfoFade()
    {
        if (bottomInfoCanvasGroup == null) return;

        bottomInfoCanvasGroup.alpha = Mathf.Lerp(
            bottomInfoCanvasGroup.alpha,
            bottomInfoTargetAlpha,
            Time.deltaTime * bottomInfoFadeSpeed
        );

        if (Mathf.Abs(bottomInfoCanvasGroup.alpha - bottomInfoTargetAlpha) < 0.01f)
            bottomInfoCanvasGroup.alpha = bottomInfoTargetAlpha;
    }

    void ShowFloatingButtonAt(Vector2 anchoredPos)
    {
        floatingTargetPos = anchoredPos;
        floatingVisible = true;
    }

    void HideFloatingButton()
    {
        floatingVisible = false;
    }

    void UpdateFloatingButtonSmooth()
    {
        if (floatingButtonRect != null)
        {
            floatingButtonRect.anchoredPosition = Vector2.Lerp(
                floatingButtonRect.anchoredPosition,
                floatingTargetPos,
                Time.deltaTime * floatingMoveSpeed
            );
        }

        if (floatingButtonCanvasGroup != null)
        {
            float targetAlpha = floatingVisible ? 1f : 0f;

            floatingButtonCanvasGroup.alpha = Mathf.Lerp(
                floatingButtonCanvasGroup.alpha,
                targetAlpha,
                Time.deltaTime * floatingFadeSpeed
            );

            bool visibleEnough = floatingButtonCanvasGroup.alpha > 0.05f;
            floatingButtonCanvasGroup.interactable = visibleEnough;
            floatingButtonCanvasGroup.blocksRaycasts = visibleEnough;
        }
    }

    void Update()
    {
        UpdateFloatingButtonSmooth();
        UpdateSearchOverlaySmooth();
        UpdateResultsFade();
        UpdateClearSearchButtonFade();
        UpdateBottomInfoFade();

        if (searchOverlayVisible && searchInput != null && searchInput.isFocused)
            lastSearchInputFocusTime = Time.unscaledTime;

        if (Input.GetKeyDown(KeyCode.Escape))
            HandleBackButton();
    }

    bool IsSearchOverlayOpen()
    {
        return searchOverlayVisible;
    }

    void UpdateSearchOverlaySmooth()
    {
        if (searchOverlayCanvasGroup == null) return;

        float targetAlpha = searchOverlayVisible ? 1f : 0f;

        searchOverlayCanvasGroup.alpha = Mathf.Lerp(
            searchOverlayCanvasGroup.alpha,
            targetAlpha,
            Time.deltaTime * searchFadeSpeed
        );

        bool visibleEnough = searchOverlayCanvasGroup.alpha > 0.05f;
        searchOverlayCanvasGroup.interactable = visibleEnough;
        searchOverlayCanvasGroup.blocksRaycasts = visibleEnough;
    }

    void UpdateResultsFade()
    {
        if (resultsCanvasGroup == null) return;

        float targetAlpha = resultsVisible ? 1f : 0f;

        resultsCanvasGroup.alpha = Mathf.Lerp(
            resultsCanvasGroup.alpha,
            targetAlpha,
            Time.deltaTime * resultsFadeSpeed
        );

        bool visibleEnough = resultsCanvasGroup.alpha > 0.05f;
        resultsCanvasGroup.interactable = visibleEnough;
        resultsCanvasGroup.blocksRaycasts = visibleEnough;
    }

    List<SearchLocationData> DeduplicateMatches(List<SearchLocationData> input)
    {
        List<SearchLocationData> output = new();
        HashSet<string> seen = new();

        foreach (var item in input)
        {
            if (item == null) continue;

            string key = $"{item.displayLabel}|{item.buildingId}|{item.preferredEntranceId}";

            if (seen.Add(key))
                output.Add(item);
        }

        return output;
    }

    public void ClearSearchInput()
    {
        if (searchInput == null) return;

        searchInput.SetTextWithoutNotify("");
        RefreshSearchResults("");
        UpdateClearSearchButtonState();
        searchInput.ActivateInputField();
        searchInput.Select();
    }

    void UpdateClearSearchButtonState()
    {
        if (clearSearchButton == null) return;
        if (searchInput == null)
        {
            clearSearchVisible = false;
            return;
        }

        clearSearchVisible = !string.IsNullOrEmpty(searchInput.text);
    }

    void UpdateClearSearchButtonFade()
    {
        if (clearSearchButtonCanvasGroup != null)
        {
            float targetAlpha = clearSearchVisible ? 1f : 0f;

            clearSearchButtonCanvasGroup.alpha = Mathf.Lerp(
                clearSearchButtonCanvasGroup.alpha,
                targetAlpha,
                Time.deltaTime * clearSearchFadeSpeed
            );

            bool visibleEnough = clearSearchButtonCanvasGroup.alpha > 0.05f;
            clearSearchButtonCanvasGroup.interactable = visibleEnough;
            clearSearchButtonCanvasGroup.blocksRaycasts = visibleEnough;
        }

        if (clearSearchButtonRect != null)
        {
            clearSearchTargetScale = clearSearchVisible ? 1f : 0.9f;

            float currentScale = clearSearchButtonRect.localScale.x;
            float nextScale = Mathf.Lerp(
                currentScale,
                clearSearchTargetScale,
                Time.deltaTime * clearSearchScaleLerpSpeed
            );

            clearSearchButtonRect.localScale = Vector3.one * nextScale;
        }
    }
}