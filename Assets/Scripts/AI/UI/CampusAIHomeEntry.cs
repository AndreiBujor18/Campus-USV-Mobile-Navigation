using System.Collections;
using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CampusAIHomeEntry : MonoBehaviour
{
    [Header("Optional UI")]
    [SerializeField] TMP_InputField inputField;
    [SerializeField] TMP_Text responseText;
    [SerializeField] ScrollRect conversationScrollRect;
    [SerializeField] CampusAIResultView resultView;

    [SerializeField] GameObject suggestionsBar;
    [SerializeField] Button suggestionsToggleButton;
    [SerializeField] TMP_Text suggestionsToggleText;
    [SerializeField] GameObject suggestionsPanel;
    [SerializeField] Transform suggestionChipsRoot;
    [SerializeField] Button suggestionChipPrefab;

    [Header("Provider")]
    [SerializeField] ApiAISettings apiSettings = new ApiAISettings();

    [Header("Debug defaults")]
    [SerializeField] string defaultQuery = "";

    [SerializeField] GameObject contextBar;
    [SerializeField] TMP_Text contextText;
    [SerializeField] Button newContextButton;
    [SerializeField] TMP_Text newContextButtonText;

    [Header("Thinking Indicator")]
    [SerializeField] CampusAIThinkingIndicator thinkingIndicator;
    [SerializeField] float minimumThinkingSeconds = 0.8f;
    [SerializeField] float thinkingFrameSeconds = 0.25f;

    Coroutine thinkingCoroutine;
    string transcriptBeforeThinkingBlock = "";
    bool thinkingBlockVisible = false;
    string alreadyRenderedUserQuery = "";

    CampusKnowledgeBase knowledgeBase;
    CampusAIOrchestrator orchestrator;
    CampusAIActionDispatcher dispatcher;

    CampusAIIntentResult lastResult;
    string lastSubmittedQuery = "";
    string transcript = "";

    bool emptyInputHintVisible = false;
    string emptyInputHintBlock = "";

    Coroutine scrollCoroutine;

    [Header("UI Polish")]
    [SerializeField] bool fadeInAssistantMessages = true;
    [SerializeField] float assistantMessageFadeSeconds = 0.5f;

    Coroutine messageFadeCoroutine;

    [Header("Suggestions Polish")]
    [SerializeField] bool fadeSuggestionsPanel = true;
    [SerializeField] float suggestionsPanelFadeSeconds = 0.18f;

    CanvasGroup suggestionsPanelCanvasGroup;
    Coroutine suggestionsPanelFadeCoroutine;

    bool suggestionsExpanded = false;
    bool hasSuggestionsAvailable = false;

    void Awake()
    {
        knowledgeBase = new CampusKnowledgeBase();
        knowledgeBase.Initialize();

        dispatcher = new CampusAIActionDispatcher(knowledgeBase);

        CampusAIProviderSet providerSet = CampusAIProviderFactory.Create(apiSettings);

        orchestrator = new CampusAIOrchestrator(
            knowledgeBase: knowledgeBase,
            primaryProvider: providerSet.PrimaryProvider,
            fallbackProvider: providerSet.FallbackProvider
        );

        Debug.Log($"[CampusAIHomeEntry] Provider mode activ: {providerSet.Description}");
    }

    async void Start()
    {
        if (inputField != null && !string.IsNullOrWhiteSpace(CampusAIReturnStateStore.LastInput))
        {
            inputField.SetTextWithoutNotify(CampusAIReturnStateStore.LastInput);
            inputField.ForceLabelUpdate();
            inputField.caretPosition = inputField.text.Length;
        }

        transcript = CampusAIReturnStateStore.LastResponse ?? string.Empty;

        if (responseText != null)
            responseText.text = transcript;

        resultView?.Clear();

        RestoreUiImmediatelyIfAvailable();

        if (lastResult == null)
            await RestoreUiAfterReturnAsync();

        RenderSuggestionChips();
        RefreshActiveContextUi();
        SetSuggestionsExpanded(false, hasSuggestionsAvailable);
        ScrollToBottom();
    }

    void OnEnable()
    {
        AppLanguagePreference.OnChanged += HandleLanguageChanged;
    }

    void OnDisable()
    {
        StopMessageFadeAndRenderFinal();
        StopSuggestionsPanelFadeAndRenderFinal();
        RemoveEmptyInputHintIfVisible();
        SaveConversationState();

        AppLanguagePreference.OnChanged -= HandleLanguageChanged;
    }

    void HandleLanguageChanged(AppLanguage language)
    {
        RemoveEmptyInputHintIfVisible();
        RefreshActiveContextUi();
        RefreshSuggestionsToggleText();
        RefreshDynamicButtonLabels();
    }

    void RefreshDynamicButtonLabels()
    {
        if (newContextButtonText != null)
            newContextButtonText.text = CampusAITexts.NewContext;
    }

    void RefreshSuggestionsToggleText()
    {
        if (suggestionsToggleText == null)
            return;

        suggestionsToggleText.text = suggestionsExpanded
            ? CampusAITexts.HideSuggestions
            : CampusAITexts.Suggestions;
    }

    void RestoreUiImmediatelyIfAvailable()
    {
        CampusAIIntentResult saved = CampusAIUiRestoreStore.Get();
        if (saved == null)
            return;

        lastResult = saved;

        resultView?.Render(
            saved,
            onActionClicked: HandleDynamicActionClicked,
            onClarificationClicked: HandleClarificationClicked
        );
    }

    void ShowThinkingForQuery(string query)
    {
        alreadyRenderedUserQuery = "";

        AppendUserMessage(query);

        alreadyRenderedUserQuery = query?.Trim() ?? "";

        transcriptBeforeThinkingBlock = transcript;
        thinkingBlockVisible = true;

        if (thinkingCoroutine != null)
            StopCoroutine(thinkingCoroutine);

        thinkingCoroutine = StartCoroutine(AnimateThinkingTextRoutine());

        ScrollToBottom();
    }

    IEnumerator AnimateThinkingTextRoutine()
    {
        string[] frames =
        {
        ".",
        "..",
        "..."
    };

        int index = 0;

        while (true)
        {
            string thinkingBlock =
                $"\n\n<b>{CampusAITexts.AssistantLabel}</b>\n{frames[index]}";

            if (responseText != null)
                responseText.text = transcriptBeforeThinkingBlock + thinkingBlock;

            ScrollToBottom();

            index = (index + 1) % frames.Length;

            yield return new WaitForSeconds(thinkingFrameSeconds);
        }
    }

    void RemoveThinkingBlockIfVisible()
    {
        if (!thinkingBlockVisible)
            return;

        thinkingBlockVisible = false;

        if (thinkingCoroutine != null)
        {
            StopCoroutine(thinkingCoroutine);
            thinkingCoroutine = null;
        }

        transcript = transcriptBeforeThinkingBlock;

        if (responseText != null)
            responseText.text = transcript;

        ScrollToBottom();
    }

    bool IsAlreadyRenderedUserQuery(string message)
    {
        if (string.IsNullOrWhiteSpace(alreadyRenderedUserQuery))
            return false;

        return string.Equals(
            alreadyRenderedUserQuery.Trim(),
            message?.Trim(),
            System.StringComparison.OrdinalIgnoreCase
        );
    }

    async Task WaitMinimumThinkingTime(float startTime)
    {
        float elapsed = Time.realtimeSinceStartup - startTime;
        float remaining = minimumThinkingSeconds - elapsed;

        if (remaining > 0f)
            await Task.Delay(Mathf.RoundToInt(remaining * 1000f));
    }

    async Task RestoreUiAfterReturnAsync()
    {
        CampusConversationState snapshot = CampusConversationMemoryService.Instance.GetSnapshot();
        if (snapshot == null)
        {
            resultView?.Clear();
            return;
        }

        string recoveryQuery = BuildUiRestoreQuery(snapshot);
        if (string.IsNullOrWhiteSpace(recoveryQuery))
        {
            resultView?.Clear();
            return;
        }

        CampusAIIntentResult rebuilt = await orchestrator.ResolveAsync(recoveryQuery);
        if (rebuilt == null)
        {
            resultView?.Clear();
            return;
        }

        lastResult = rebuilt;
        CampusAIUiRestoreStore.Save(lastResult);

        resultView?.Render(
            rebuilt,
            onActionClicked: HandleDynamicActionClicked,
            onClarificationClicked: HandleClarificationClicked
        );
    }

    string BuildUiRestoreQuery(CampusConversationState snapshot)
    {
        if (snapshot == null)
            return string.Empty;

        if (snapshot.HasActiveContext())
        {
            string label = !string.IsNullOrWhiteSpace(snapshot.activeContextDisplayName)
                ? snapshot.activeContextDisplayName
                : snapshot.activeContextEntityId;

            if (!string.IsNullOrWhiteSpace(label))
                return $"Unde este {label}?";
        }

        if (snapshot.HasResolvedEntity())
        {
            string label = !string.IsNullOrWhiteSpace(snapshot.lastEntityDisplayName)
                ? snapshot.lastEntityDisplayName
                : snapshot.lastEntityId;

            if (!string.IsNullOrWhiteSpace(label))
                return $"Unde este {label}?";
        }

        return string.Empty;
    }

    public void OpenAssistantPlaceholder()
    {
        AppendAssistantMessage(CampusAITexts.AssistantReady);
        resultView?.Clear();
        SaveConversationState();
    }

    public void SubmitFromInput()
    {
        if (inputField == null)
            return;

        string query = inputField.text.Trim();

        // Let SubmitQueryAsync handle empty input locally.
        // It will show a short localized hint, without using the old debug default query
        // and without starting the AI/provider flow.
        _ = SubmitQueryAsync(query, updateInputField: false);
    }

    void ClearExecutableUiForPendingQuery()
    {
        // Nu resetăm memoria conversațională.
        // Doar ascundem UI-ul executabil vechi până vine răspunsul nou.

        lastResult = null;

        resultView?.Clear();

        CampusAIUiRestoreStore.Clear();

        ClearSuggestionChips();
        hasSuggestionsAvailable = false;
        SetSuggestionsExpanded(false, false);

        RefreshActiveContextUi();
    }

    async Task SubmitQueryAsync(string query, bool updateInputField)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            AppendEmptyInputHint();
            return;
        }

        RemoveEmptyInputHintIfVisible();

        ClearExecutableUiForPendingQuery();

        if (updateInputField && inputField != null)
        {
            inputField.SetTextWithoutNotify(query);
            inputField.ForceLabelUpdate();
            inputField.caretPosition = inputField.text.Length;
        }

        ShowThinkingForQuery(query);

        try
        {
            await Task.Delay(Mathf.RoundToInt(minimumThinkingSeconds * 1000f));

            if (TryBuildAdministrativeDirectQuery(query, out string administrativeDirectQuery))
            {
                Debug.Log($"[CampusAIHomeEntry] Admin direct rewrite: '{query}' -> '{administrativeDirectQuery}'");

                await ResolveAndRenderAsync(administrativeDirectQuery, updateInputField: false);
                return;
            }

            if (await TryHandleEnglishActionFollowUpBridgeAsync(query))
                return;

            if (await TryHandleEnglishContextualInfoBridgeAsync(query))
                return;

            if (await TryHandleClarificationContinuationAsync(query))
                return;

            if (TryHandleOrphanClarificationSelection(query))
                return;

            bool hasExplicitDestinationInAction = LooksLikeActionWithExplicitDestination(query);

            if (!hasExplicitDestinationInAction && await TryHandleFollowUpQueryAsync(query))
                return;

            if (await TryHandleContextualInfoFollowUpAsync(query))
                return;

            if (await TryHandleCampusStaticReplyAsync(query))
                return;

            await ResolveAndRenderAsync(query, updateInputField: false);
        }
        finally
        {
            alreadyRenderedUserQuery = "";

            if (thinkingBlockVisible)
                RemoveThinkingBlockIfVisible();
        }
    }

    bool TryBuildAdministrativeDirectQuery(string rawQuery, out string directQuery)
    {
        directQuery = string.Empty;

        string q = NormalizeAdminQuery(rawQuery);
        if (string.IsNullOrWhiteSpace(q))
            return false;

        string intent = ResolveAdministrativeIntentLabel(q);
        if (string.IsNullOrWhiteSpace(intent))
            return false;

        string faculty = ResolveAdministrativeFacultyLabel(q);
        if (string.IsNullOrWhiteSpace(faculty))
            return false;

        directQuery = $"{intent} {faculty}";
        return true;
    }

    string ResolveAdministrativeIntentLabel(string q)
    {
        // Keep this direct resolver stricter than the general candidate search:
        // it is used before clarification, so clear English administrative requests
        // should go directly to the intended entity.
        if (ContainsAnyAdmin(q,
            "admitere",
            "admiterea",
            "inscriere",
            "inscrierea",
            "inscrieri",
            "dosar",
            "dosare",
            "admission",
            "admissions",
            "admission office",
            "admissions office",
            "enrollment",
            "application office"))
        {
            return "Admitere";
        }

        if (ContainsAnyAdmin(q,
            "decanat",
            "decanatul",
            "decanului",
            "decan",
            "dean office",
            "dean's office",
            "deans office",
            "deanery"))
        {
            return "Decanat";
        }

        if (ContainsAnyAdmin(q,
            "secretariat",
            "secretariatul",
            "secretariatului",
            "faculty office",
            "student office",
            "faculty secretariat",
            "secretary office"))
        {
            return "Secretariat";
        }

        return string.Empty;
    }

    string ResolveAdministrativeFacultyLabel(string q)
    {
        if (ContainsAnyAdmin(q,
            "fiesc",
            "calculatoare",
            "cti",
            "automatica",
            "electronica",
            "inginerie electrica",
            "computer science",
            "computers",
            "automation",
            "electronics",
            "electrical engineering"))
            return "FIESC";

        if (ContainsAnyAdmin(q,
            "fdsa",
            "drept",
            "stiinte administrative",
            "administratie publica",
            "law",
            "administrative sciences",
            "public administration"))
            return "FDSA";

        if (ContainsAnyAdmin(q,
            "feaa",
            "economie",
            "contabilitate",
            "marketing",
            "afaceri",
            "administratie si afaceri",
            "economics",
            "business",
            "accounting"))
            return "FEAA";

        if (ContainsAnyAdmin(q,
            "fia",
            "inginerie alimentara",
            "alimentara",
            "food engineering",
            "food science"))
            return "FIA";

        if (ContainsAnyAdmin(q,
            "fimar",
            "fim",
            "inginerie mecanica",
            "mecanica",
            "autovehicule",
            "robotica",
            "mechanical engineering",
            "vehicles",
            "automotive",
            "robotics"))
            return "FIMAR";

        if (ContainsAnyAdmin(q,
            "flsc",
            "litere",
            "stiinte ale comunicarii",
            "comunicare",
            "jurnalism",
            "romana",
            "letters",
            "communication sciences",
            "communication",
            "journalism",
            "romanian"))
            return "FLSC";

        if (ContainsAnyAdmin(q,
            "fmsb",
            "medicina",
            "stiinte biologice",
            "biologie",
            "nutritie",
            "medicine",
            "biological sciences",
            "biology",
            "nutrition"))
            return "FMSB";

        if (ContainsAnyAdmin(q,
            "silvicultura",
            "paduri",
            "forestier",
            "forestry",
            "forest",
            "forests"))
            return "Silvicultură";

        if (ContainsAnyAdmin(q,
            "fpse",
            "fse",
            "psihologie",
            "stiinte ale educatiei",
            "educatie",
            "pedagogie",
            "psychology",
            "education sciences",
            "education",
            "pedagogy"))
            return "FPSE";

        return string.Empty;
    }

    bool ContainsAnyAdmin(string q, params string[] terms)
    {
        if (string.IsNullOrWhiteSpace(q) || terms == null)
            return false;

        foreach (var term in terms)
        {
            if (string.IsNullOrWhiteSpace(term))
                continue;

            if (q.Contains(NormalizeAdminQuery(term)))
                return true;
        }

        return false;
    }

    string NormalizeAdminQuery(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        string s = value.Trim().ToLowerInvariant();

        s = s.Replace("ă", "a").Replace("â", "a").Replace("î", "i");
        s = s.Replace("ș", "s").Replace("ş", "s");
        s = s.Replace("ț", "t").Replace("ţ", "t");

        return s;
    }

    async Task<bool> TryHandleCampusStaticReplyAsync(string query)
    {
        if (!CampusSmallTalkAndDomainGuard.TryResolve(query, out string assistantMessage))
            return false;

        lastSubmittedQuery = query;

        //AppendUserMessage(query);

        lastResult = null;
        resultView?.Clear();

        RenderSuggestionChips();
        RefreshActiveContextUi();
        SetSuggestionsExpanded(false, hasSuggestionsAvailable);

        int delayMs = UnityEngine.Random.Range(700, 1101);
        await Task.Delay(delayMs);

        AppendAssistantMessage(assistantMessage);

        ScrollToBottom();
        SaveConversationState();
        return true;
    }

    public async void HandleSuggestionChipClicked(string query)
    {
        SetSuggestionsExpanded(false, hasSuggestionsAvailable);
        await SubmitQueryAsync(query, updateInputField: true);
    }

    bool TryAutoDispatchRequestedAction(string query, CampusAIIntentResult result)
    {
        if (result == null || result.requiresClarification)
            return false;

        if (!TryResolveRequestedAction(query, result, out CampusAIActionType actionType))
            return false;

        if (!result.HasAction(actionType))
            return false;

        if (dispatcher.Dispatch(result, actionType, out string status))
        {
            AppendAssistantNote($"{CampusAITexts.ExecutionPrefix}: {CampusAITexts.LocalizeExecutionStatus(status)}");

            CampusConversationMemoryService.Instance.PromoteLastResolvedEntityToActiveContext("explicit_user_action");
            RefreshActiveContextUi();

            return true;
        }

        AppendAssistantNote($"{CampusAITexts.ExecutionBlockedPrefix}: {CampusAITexts.LocalizeExecutionStatus(status)}");
        return false;
    }

    bool TryResolveRequestedAction(string query, CampusAIIntentResult result, out CampusAIActionType actionType)
    {
        actionType = CampusAIActionType.ShowOnMap;

        string q = NormalizeAdminQuery(query);

        if (LooksLikeStartNavigationCommand(q) || result.intent == CampusIntentType.StartNavigation)
        {
            actionType = CampusAIActionType.StartNavigation;
            return true;
        }

        if (LooksLikeShowOnMapCommand(q) || result.intent == CampusIntentType.ShowOnMap)
        {
            actionType = CampusAIActionType.ShowOnMap;
            return true;
        }

        return false;
    }

    bool LooksLikeShowOnMapCommand(string q)
    {
        return ContainsAnyAdmin(q,
            "arata pe harta",
            "arata-mi pe harta",
            "arata mi pe harta",
            "arata harta",
            "arata pe map",
            "show on map",
            "show me on map",
            "show it on map"
        );
    }

    bool LooksLikeStartNavigationCommand(string q)
    {
        return ContainsAnyAdmin(q,
            "du ma la",
            "du-ma la",
            "du ma pana la",
            "du-ma pana la",
            "du ma catre",
            "du-ma catre",
            "navigheaza la",
            "navigheaza catre",
            "porneste navigatia",
            "porneste navigarea",
            "porneste navigatia catre",
            "porneste navigarea catre",
            "start navigation",
            "navigate to",
            "take me to",
            "guide me to"
        );
    }

    async Task ResolveAndRenderAsync(string query, bool updateInputField)
    {
        if (string.IsNullOrWhiteSpace(query))
            return;

        if (updateInputField && inputField != null)
        {
            inputField.SetTextWithoutNotify(query);
            inputField.ForceLabelUpdate();
            inputField.caretPosition = inputField.text.Length;
        }

        lastSubmittedQuery = query;

        CampusAIIntentResult result = await orchestrator.ResolveAsync(query);
        CampusConversationMemoryService.Instance.UpdateFromResult(query, result);

        lastResult = result;
        CampusAIUiRestoreStore.Save(lastResult);
        RefreshActiveContextUi();

        AppendAssistantMessage(result != null ? CampusAITexts.LocalizeAssistantMessage(result.message) : CampusAITexts.NoAIResult);

        if (TryAutoDispatchRequestedAction(query, result))
        {
            ScrollToBottom();
            SaveConversationState();
            return;
        }

        resultView?.Render(
            result,
            onActionClicked: HandleDynamicActionClicked,
            onClarificationClicked: HandleClarificationClicked
        );

        RenderSuggestionChips();

        ScrollToBottom();
        SaveConversationState();
    }

    bool LooksLikeActionWithExplicitDestination(string rawQuery)
    {
        string q = NormalizeAdminQuery(rawQuery);

        if (string.IsNullOrWhiteSpace(q))
            return false;

        string destination = ExtractDestinationAfterActionPrefix(q);

        if (string.IsNullOrWhiteSpace(destination))
            return false;

        return !LooksLikePureFollowUpTarget(destination);
    }

    string ExtractDestinationAfterActionPrefix(string q)
    {
        string[] prefixes =
        {
        "arata pe harta ",
        "arata-mi pe harta ",
        "arata mi pe harta ",
        "arata pe mapa ",
        "arata-mi ",
        "arata mi ",
        "arata ",

        "du ma la ",
        "du-ma la ",
        "du ma catre ",
        "du-ma catre ",
        "du ma pana la ",
        "du-ma pana la ",
        "navigheaza la ",
        "navigheaza catre ",
        "porneste navigatia catre ",
        "porneste navigarea catre ",

        "show on map ",
        "show me on map ",
        "show me the map for ",
        "navigate to ",
        "take me to ",
        "guide me to "
    };

        for (int i = 0; i < prefixes.Length; i++)
        {
            string prefix = NormalizeAdminQuery(prefixes[i]);

            if (q.StartsWith(prefix))
                return q.Substring(prefix.Length).Trim();
        }

        return string.Empty;
    }

    bool LooksLikePureFollowUpTarget(string destination)
    {
        string d = NormalizeAdminQuery(destination);

        return d == "acolo" ||
               d == "aici" ||
               d == "asta" ||
               d == "aceasta" ||
               d == "el" ||
               d == "ea" ||
               d == "it" ||
               d == "there" ||
               d == "this";
    }

    async Task<bool> TryHandleEnglishActionFollowUpBridgeAsync(string query)
    {
        if (!AppLanguagePreference.IsEnglish)
            return false;

        if (!TryResolveEnglishActionQuery(query, out CampusAIActionType actionType))
            return false;

        // Important: SubmitQueryAsync clears the old executable UI before processing a new query.
        // Therefore lastResult may be null here even though the session memory still contains
        // a valid active entity. Reuse the normal follow-up resolver so it can rebuild the
        // executable result from CampusConversationMemoryService.
        //if (await TryHandleFollowUpQueryAsync(query))
        //return true;
        bool hasExplicitDestinationInAction = LooksLikeActionWithExplicitDestination(query);

        if (!hasExplicitDestinationInAction && await TryHandleFollowUpQueryAsync(query))
            return true;

        AppendAssistantMessage(CampusAITexts.NeedDestinationFirst);
        ScrollToBottom();
        SaveConversationState();
        return true;
    }

    bool TryResolveEnglishActionQuery(string query, out CampusAIActionType actionType)
    {
        actionType = CampusAIActionType.ShowOnMap;
        string q = NormalizeEnglishBridgeQuery(query);

        if (string.IsNullOrWhiteSpace(q))
            return false;

        if (q == "show on map" || q == "show me on map" || q == "show it on map" ||
            q == "show me the map" || q == "map" || q == "on map")
        {
            actionType = CampusAIActionType.ShowOnMap;
            return true;
        }

        if (q == "start navigation" || q == "start navigation to it" || q == "navigate" ||
            q == "navigate there" || q == "take me there" || q == "guide me there")
        {
            actionType = CampusAIActionType.StartNavigation;
            return true;
        }

        return false;
    }

    async Task<bool> TryHandleEnglishContextualInfoBridgeAsync(string query)
    {
        if (!AppLanguagePreference.IsEnglish)
            return false;

        if (!TryResolveEnglishInfoKind(query, out string infoKind))
            return false;

        CampusConversationState snapshot = CampusConversationMemoryService.Instance.GetSnapshot();
        string entityId = snapshot != null && snapshot.HasActiveContext()
            ? NormalizeEnglishBridgeQuery(snapshot.activeContextEntityId)
            : string.Empty;

        if (string.IsNullOrWhiteSpace(entityId))
        {
            AppendAssistantMessage(CampusAITexts.WhichLocationDoYouMean);
            ScrollToBottom();
            SaveConversationState();
            return true;
        }

        string rewritten = BuildEnglishInfoRewrite(entityId, infoKind);
        if (string.IsNullOrWhiteSpace(rewritten))
        {
            AppendAssistantMessage(CampusAITexts.WhichLocationDoYouMean);
            ScrollToBottom();
            SaveConversationState();
            return true;
        }

        await ResolveAndRenderAsync(rewritten, updateInputField: false);
        return true;
    }

    bool TryResolveEnglishInfoKind(string query, out string infoKind)
    {
        infoKind = string.Empty;
        string q = NormalizeEnglishBridgeQuery(query);

        if (string.IsNullOrWhiteSpace(q))
            return false;

        if (q.Contains("open now") || q == "is it open" || q == "is it open now" || q.Contains("currently open"))
        {
            infoKind = "open";
            return true;
        }

        if (q.Contains("what time does it close") || q.Contains("when does it close") || q.Contains("closing time") || q.Contains("close today"))
        {
            infoKind = "closing";
            return true;
        }

        if (q.Contains("schedule") || q.Contains("opening hours") || q.Contains("program"))
        {
            infoKind = "schedule";
            return true;
        }

        if (q.Contains("events today") || q == "today" || q.Contains("today events"))
        {
            infoKind = "events_today";
            return true;
        }

        if (q.Contains("this week") || q.Contains("week events") || q.Contains("events this week"))
        {
            infoKind = "events_week";
            return true;
        }

        if (q.Contains("events") || q.Contains("what is on"))
        {
            infoKind = "events";
            return true;
        }

        return false;
    }

    string BuildEnglishInfoRewrite(string entityId, string infoKind)
    {
        switch (entityId)
        {
            case "biblioteca":
            case "library":
                if (infoKind == "open") return "Este deschisă biblioteca acum?";
                if (infoKind == "closing") return "La ce oră se închide biblioteca?";
                if (infoKind == "schedule") return "Care este programul bibliotecii?";
                break;

            case "complex_natatie":
            case "swimming_pool":
            case "pool":
                if (infoKind == "open") return "Este deschis bazinul acum?";
                if (infoKind == "closing") return "La ce oră se închide bazinul?";
                if (infoKind == "schedule") return "Care este programul bazinului?";
                break;

            case "auditorium_joseph_schmidt":
            case "auditorium":
                if (infoKind == "events_today") return "Ce evenimente sunt azi la Auditorium Joseph Schmidt?";
                if (infoKind == "events_week") return "Ce evenimente sunt săptămâna asta la Auditorium Joseph Schmidt?";
                if (infoKind == "events") return "Ce evenimente sunt la Auditorium Joseph Schmidt?";
                break;
        }

        return string.Empty;
    }

    string NormalizeEnglishBridgeQuery(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        return value.Trim()
            .ToLowerInvariant()
            .Replace("?", "")
            .Replace("!", "")
            .Replace(".", "")
            .Replace("'", "")
            .Trim();
    }

    bool TryHandleOrphanClarificationSelection(string query)
    {
        string q = NormalizeEnglishBridgeQuery(query);
        if (string.IsNullOrWhiteSpace(q))
            return false;

        bool looksLikeOrdinal =
            q == "1" || q == "2" || q == "3" || q == "4" ||
            q == "first" || q == "first option" || q == "the first" || q == "the first option" ||
            q == "second" || q == "second option" || q == "the second" || q == "the second option" ||
            q == "third" || q == "third option" || q == "the third" || q == "the third option" ||
            q == "fourth" || q == "fourth option" || q == "the fourth" || q == "the fourth option" ||
            q == "last" || q == "last option" || q == "the last" || q == "the last option" ||
            q == "prima" || q == "primul" || q == "a doua" || q == "a treia" || q == "ultima" || q == "ultimul";

        if (!looksLikeOrdinal)
            return false;

        CampusConversationState state = CampusConversationMemoryService.Instance.GetSnapshot();
        bool hasActiveClarification =
            state != null &&
            state.awaitingClarification &&
            state.lastClarificationOptions != null &&
            state.lastClarificationOptions.Length > 0;

        if (hasActiveClarification)
            return false;

        AppendAssistantMessage(CampusAITexts.NoActiveClarification);
        ScrollToBottom();
        SaveConversationState();
        return true;
    }

    async Task<bool> TryHandleClarificationContinuationAsync(string query)
    {
        if (!CampusClarificationContinuationResolver.TryResolve(query, out string selectedOption) ||
            string.IsNullOrWhiteSpace(selectedOption))
        {
            return false;
        }

        //AppendUserMessage(query);
        await ResolveAndRenderAsync(selectedOption, updateInputField: false);
        return true;
    }

    async Task<bool> TryHandleFollowUpQueryAsync(string query)
    {
        if (!CampusFollowUpResolver.TryResolve(query, out CampusFollowUpDecision decision) || !decision.success)
            return false;

        //AppendUserMessage(query);

        CampusAIActionType actionType =
            decision.actionType == CampusFollowUpActionType.ShowOnMap
                ? CampusAIActionType.ShowOnMap
                : CampusAIActionType.StartNavigation;

        CampusAIIntentResult executableResult = lastResult;

        if (executableResult == null)
        {
            executableResult = await TryRebuildExecutableResultForFollowUpAsync(decision, actionType);
            if (executableResult != null)
                lastResult = executableResult;
        }

        if (executableResult == null)
        {
            AppendAssistantNote(CampusAITexts.CannotRebuildActionContext);
            ScrollToBottom();
            SaveConversationState();
            return true;
        }

        if (dispatcher.Dispatch(executableResult, actionType, out string status))
        {
            AppendAssistantNote($"{CampusAITexts.ExecutionPrefix}: {CampusAITexts.LocalizeExecutionStatus(status)}");
            CampusConversationMemoryService.Instance.PromoteLastResolvedEntityToActiveContext("follow_up_action");
            RefreshActiveContextUi();
        }
        else
        {
            AppendAssistantNote($"{CampusAITexts.ExecutionBlockedPrefix}: {CampusAITexts.LocalizeExecutionStatus(status)}");
        }

        RenderSuggestionChips();

        ScrollToBottom();
        SaveConversationState();
        return true;
    }

    async Task<CampusAIIntentResult> TryRebuildExecutableResultForFollowUpAsync(
    CampusFollowUpDecision decision,
    CampusAIActionType actionType)
    {
        string recoveryQuery = BuildRecoveryQuery(decision, actionType);
        if (string.IsNullOrWhiteSpace(recoveryQuery))
            return null;

        CampusAIIntentResult rebuilt = await orchestrator.ResolveAsync(recoveryQuery);
        if (rebuilt == null)
            return null;

        CampusConversationMemoryService.Instance.UpdateFromResult(recoveryQuery, rebuilt);
        return rebuilt;
    }

    string BuildRecoveryQuery(CampusFollowUpDecision decision, CampusAIActionType actionType)
    {
        string label = !string.IsNullOrWhiteSpace(decision.entityDisplayName)
            ? decision.entityDisplayName
            : decision.entityId;

        if (string.IsNullOrWhiteSpace(label))
            return string.Empty;

        switch (actionType)
        {
            case CampusAIActionType.ShowOnMap:
                return AppLanguagePreference.IsEnglish
                    ? $"Where is {label}?"
                    : $"Unde este {label}?";

            case CampusAIActionType.StartNavigation:
                return AppLanguagePreference.IsEnglish
                    ? $"Start navigation to {label}"
                    : $"Du-mă la {label}";

            default:
                return label;
        }
    }

    async Task<bool> TryHandleContextualInfoFollowUpAsync(string query)
    {
        if (!CampusContextualInfoFollowUpResolver.TryResolve(query, out CampusContextualInfoFollowUpDecision decision) ||
            !decision.success ||
            string.IsNullOrWhiteSpace(decision.rewrittenQuery))
        {
            return false;
        }

        //AppendUserMessage(query);
        await ResolveAndRenderAsync(decision.rewrittenQuery, updateInputField: false);
        return true;
    }

    void HandleDynamicActionClicked(CampusAIActionType actionType)
    {
        if (lastResult == null)
        {
            AppendAssistantNote(CampusAITexts.NoExecutableResult);
            SaveConversationState();
            return;
        }

        if (dispatcher.Dispatch(lastResult, actionType, out string status))
        {
            AppendAssistantNote($"{CampusAITexts.ExecutionPrefix}: {CampusAITexts.LocalizeExecutionStatus(status)}");
            CampusConversationMemoryService.Instance.PromoteLastResolvedEntityToActiveContext("action_dispatch");
            RefreshActiveContextUi();
        }
        else
        {
            AppendAssistantNote($"{CampusAITexts.ExecutionBlockedPrefix}: {CampusAITexts.LocalizeExecutionStatus(status)}");
        }

        RenderSuggestionChips();

        ScrollToBottom();
        SaveConversationState();
    }

    public async void HandleClarificationClicked(string option)
    {
        if (string.IsNullOrWhiteSpace(option))
            return;

        AppendUserMessage(option);
        await ResolveAndRenderAsync(option, updateInputField: true);
    }

    public void ClearConversation()
    {
        transcript = string.Empty;
        emptyInputHintVisible = false;
        emptyInputHintBlock = string.Empty;
        lastResult = null;
        lastSubmittedQuery = string.Empty;

        if (responseText != null)
            responseText.text = string.Empty;

        if (inputField != null)
        {
            inputField.SetTextWithoutNotify(string.Empty);
            inputField.ForceLabelUpdate();
        }

        resultView?.Clear();
        ClearSuggestionChips();

        CampusAIReturnStateStore.SaveConversation(string.Empty, string.Empty);
        CampusConversationMemoryService.Instance.Reset();
        CampusAIUiRestoreStore.Clear();
        RefreshActiveContextUi();

        SetSuggestionsExpanded(false, false);
        ScrollToBottom();
    }

    string GetInputOrDefault()
    {
        if (inputField != null && !string.IsNullOrWhiteSpace(inputField.text))
            return inputField.text.Trim();

        return string.Empty;
    }

    void AppendEmptyInputHint()
    {
        RemoveEmptyInputHintIfVisible();
        RemoveThinkingBlockIfVisible();

        emptyInputHintBlock = $"<i>{EscapeRichText(CampusAITexts.EmptyQuestion)}</i>";
        AppendBlock(emptyInputHintBlock);
        emptyInputHintVisible = true;
    }

    void RemoveEmptyInputHintIfVisible()
    {
        if (!emptyInputHintVisible)
            return;

        if (!string.IsNullOrEmpty(emptyInputHintBlock) && !string.IsNullOrEmpty(transcript))
        {
            string expectedWithSeparator = "\n\n" + emptyInputHintBlock;

            if (transcript.EndsWith(expectedWithSeparator, StringComparison.Ordinal))
            {
                transcript = transcript.Substring(0, transcript.Length - expectedWithSeparator.Length);
            }
            else if (transcript.Equals(emptyInputHintBlock, StringComparison.Ordinal))
            {
                transcript = string.Empty;
            }
            else if (transcript.EndsWith(emptyInputHintBlock, StringComparison.Ordinal))
            {
                int index = transcript.LastIndexOf(emptyInputHintBlock, StringComparison.Ordinal);
                if (index >= 0)
                    transcript = transcript.Substring(0, index).TrimEnd();
            }
        }

        emptyInputHintVisible = false;
        emptyInputHintBlock = string.Empty;

        if (responseText != null)
            responseText.text = transcript;
    }

    void AppendUserMessage(string message)
    {
        if (IsAlreadyRenderedUserQuery(message))
        {
            alreadyRenderedUserQuery = "";
            return;
        }

        // The user message is rendered immediately because the thinking indicator
        // starts right after it and also updates the same transcript TextMeshPro field.
        AppendBlock(
            $"<align=\"right\"><b>{CampusAITexts.UserLabel}</b>\n{EscapeRichText(message)}</align>",
            animate: false
        );
    }

    void AppendAssistantMessage(string message)
    {
        RemoveThinkingBlockIfVisible();

        AppendBlock(
            $"<b>{CampusAITexts.AssistantLabel}</b>\n{EscapeRichText(message)}",
            animate: true
        );
    }

    void AppendAssistantNote(string message)
    {
        RemoveThinkingBlockIfVisible();

        AppendBlock(
            $"<i>{EscapeRichText(message)}</i>",
            animate: true
        );
    }

    void AppendBlock(string block, bool animate = true)
    {
        if (string.IsNullOrWhiteSpace(block))
            return;

        StopMessageFadeAndRenderFinal();

        string previousTranscript = transcript;
        string separator = !string.IsNullOrWhiteSpace(previousTranscript) ? "\n\n" : string.Empty;

        transcript = previousTranscript + separator + block;

        if (responseText != null)
        {
            bool canAnimate =
                animate &&
                fadeInAssistantMessages &&
                assistantMessageFadeSeconds > 0.01f &&
                isActiveAndEnabled &&
                gameObject.activeInHierarchy;

            if (canAnimate)
            {
                messageFadeCoroutine = StartCoroutine(
                    FadeInAppendedBlock(previousTranscript, separator, block)
                );
            }
            else
            {
                responseText.text = transcript;
            }
        }

        ScrollToBottom();
    }

    IEnumerator FadeInAppendedBlock(string previousTranscript, string separator, string block)
    {
        float elapsed = 0f;

        while (elapsed < assistantMessageFadeSeconds)
        {
            float t = Mathf.Clamp01(elapsed / assistantMessageFadeSeconds);
            int alpha = Mathf.RoundToInt(Mathf.Lerp(0f, 255f, t));
            string alphaHex = alpha.ToString("X2");

            if (responseText != null)
                responseText.text = previousTranscript + separator + $"<alpha=#{alphaHex}>{block}";

            ScrollToBottom();

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        if (responseText != null)
            responseText.text = transcript;

        messageFadeCoroutine = null;
        ScrollToBottom();
    }

    void StopMessageFadeAndRenderFinal()
    {
        if (messageFadeCoroutine == null)
            return;

        StopCoroutine(messageFadeCoroutine);
        messageFadeCoroutine = null;

        if (responseText != null)
            responseText.text = transcript;
    }

    void ScrollToBottom()
    {
        if (conversationScrollRect == null)
            return;

        if (scrollCoroutine != null)
            StopCoroutine(scrollCoroutine);

        scrollCoroutine = StartCoroutine(ScrollToBottomDeferred());
    }

    IEnumerator ScrollToBottomDeferred()
    {
        yield return null;
        yield return new WaitForEndOfFrame();

        Canvas.ForceUpdateCanvases();

        if (conversationScrollRect.content != null)
            LayoutRebuilder.ForceRebuildLayoutImmediate(conversationScrollRect.content);

        conversationScrollRect.verticalNormalizedPosition = 0f;

        Canvas.ForceUpdateCanvases();
        scrollCoroutine = null;
    }

    void SaveConversationState()
    {
        CampusAIReturnStateStore.SaveConversation(
            inputField != null ? inputField.text : lastSubmittedQuery,
            transcript
        );
    }

    string EscapeRichText(string value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        return value
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;");
    }

    void RenderSuggestionChips()
    {
        ClearSuggestionChips();

        if (suggestionChipsRoot == null || suggestionChipPrefab == null)
        {
            hasSuggestionsAvailable = false;
            SetSuggestionsExpanded(false, false);
            return;
        }

        CampusConversationState snapshot = CampusConversationMemoryService.Instance.GetSnapshot();
        var suggestions = CampusSuggestionBuilder.Build(snapshot);

        //Debug.Log("[AI Suggestions] count = " + suggestions.Count);

        if (suggestions == null || suggestions.Count == 0)
        {
            hasSuggestionsAvailable = false;
            SetSuggestionsExpanded(false, false);
            return;
        }

        hasSuggestionsAvailable = true;

        for (int i = 0; i < suggestions.Count; i++)
        {

            CampusSuggestionChipModel chip = suggestions[i];
            if (chip == null || !chip.IsValid())
                continue;

            Button button = Instantiate(suggestionChipPrefab, suggestionChipsRoot);
            if (button == null)
                continue;

            TMP_Text text = button.GetComponentInChildren<TMP_Text>(true);
            if (text != null)
                text.text = chip.label;

            string query = chip.queryToSubmit;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => HandleSuggestionChipClicked(query));

            //Debug.Log("[AI Suggestions] add = " + chip.label);
        }

        SetSuggestionsExpanded(false, true);
    }

    void ClearSuggestionChips()
    {
        if (suggestionChipsRoot != null)
        {
            for (int i = suggestionChipsRoot.childCount - 1; i >= 0; i--)
                Destroy(suggestionChipsRoot.GetChild(i).gameObject);
        }

        hasSuggestionsAvailable = false;
    }

    public void ToggleSuggestionsPanel()
    {
        if (!hasSuggestionsAvailable)
        {
            SetSuggestionsExpanded(false, false);
            return;
        }

        SetSuggestionsExpanded(!suggestionsExpanded, true);
    }

    void SetSuggestionsExpanded(bool expanded, bool visible, bool animate = true)
    {
        suggestionsExpanded = visible && expanded;

        if (suggestionsBar != null)
            suggestionsBar.SetActive(visible);

        SetSuggestionsPanelVisible(visible && suggestionsExpanded, animate);

        if (suggestionsToggleButton != null)
            suggestionsToggleButton.gameObject.SetActive(visible);

        RefreshSuggestionsToggleText();

        RefreshActiveContextUi();
    }

    void SetSuggestionsPanelVisible(bool visible, bool animate)
    {
        if (suggestionsPanel == null)
            return;

        CanvasGroup canvasGroup = GetSuggestionsPanelCanvasGroup();

        if (suggestionsPanelFadeCoroutine != null)
        {
            StopCoroutine(suggestionsPanelFadeCoroutine);
            suggestionsPanelFadeCoroutine = null;
        }

        bool shouldAnimate =
            fadeSuggestionsPanel &&
            animate &&
            suggestionsPanelFadeSeconds > 0f &&
            canvasGroup != null;

        if (!shouldAnimate)
        {
            suggestionsPanel.SetActive(visible);

            if (canvasGroup != null)
            {
                canvasGroup.alpha = visible ? 1f : 0f;
                canvasGroup.interactable = visible;
                canvasGroup.blocksRaycasts = visible;
            }

            return;
        }

        if (visible)
        {
            bool wasActive = suggestionsPanel.activeSelf;
            suggestionsPanel.SetActive(true);

            if (!wasActive)
                canvasGroup.alpha = 0f;

            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;

            suggestionsPanelFadeCoroutine = StartCoroutine(
                FadeSuggestionsPanelRoutine(canvasGroup, 1f, deactivateAfter: false)
            );
        }
        else
        {
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            suggestionsPanelFadeCoroutine = StartCoroutine(
                FadeSuggestionsPanelRoutine(canvasGroup, 0f, deactivateAfter: true)
            );
        }
    }

    CanvasGroup GetSuggestionsPanelCanvasGroup()
    {
        if (suggestionsPanel == null)
            return null;

        if (suggestionsPanelCanvasGroup == null)
        {
            suggestionsPanelCanvasGroup = suggestionsPanel.GetComponent<CanvasGroup>();

            if (suggestionsPanelCanvasGroup == null)
                suggestionsPanelCanvasGroup = suggestionsPanel.AddComponent<CanvasGroup>();
        }

        return suggestionsPanelCanvasGroup;
    }

    IEnumerator FadeSuggestionsPanelRoutine(CanvasGroup canvasGroup, float targetAlpha, bool deactivateAfter)
    {
        if (canvasGroup == null)
        {
            suggestionsPanelFadeCoroutine = null;
            yield break;
        }

        float startAlpha = canvasGroup.alpha;
        float duration = Mathf.Max(0.01f, suggestionsPanelFadeSeconds);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;

        bool visible = targetAlpha > 0.5f;
        canvasGroup.interactable = visible;
        canvasGroup.blocksRaycasts = visible;

        if (deactivateAfter && suggestionsPanel != null)
            suggestionsPanel.SetActive(false);

        suggestionsPanelFadeCoroutine = null;
    }

    void StopSuggestionsPanelFadeAndRenderFinal()
    {
        if (suggestionsPanelFadeCoroutine != null)
        {
            StopCoroutine(suggestionsPanelFadeCoroutine);
            suggestionsPanelFadeCoroutine = null;
        }

        if (suggestionsPanel == null)
            return;

        CanvasGroup canvasGroup = GetSuggestionsPanelCanvasGroup();
        bool visible = hasSuggestionsAvailable && suggestionsExpanded;

        suggestionsPanel.SetActive(visible);

        if (canvasGroup != null)
        {
            canvasGroup.alpha = visible ? 1f : 0f;
            canvasGroup.interactable = visible;
            canvasGroup.blocksRaycasts = visible;
        }
    }

    void RefreshActiveContextUi()
    {
        if (contextBar == null)
            return;

        CampusConversationState snapshot = CampusConversationMemoryService.Instance.GetSnapshot();
        bool hasContext = snapshot != null && snapshot.HasActiveContext();

        if (suggestionsExpanded)
        {
            contextBar.SetActive(false);
            return;
        }

        contextBar.SetActive(true);

        if (contextText != null)
        {
            if (hasContext)
            {
                string label = !string.IsNullOrWhiteSpace(snapshot.activeContextDisplayName)
                    ? snapshot.activeContextDisplayName
                    : snapshot.activeContextEntityId;

                contextText.text = $"{CampusAITexts.ContextPrefix}: {CampusAITexts.LocalizeCandidateLabel(label)}";
            }
            else
            {
                contextText.text = $"{CampusAITexts.ContextPrefix}: {CampusAITexts.ContextNone}";
            }
        }

        if (newContextButton != null)
            newContextButton.gameObject.SetActive(hasContext);

        RefreshDynamicButtonLabels();
    }

    public void HandleResetContextClicked()
    {
        CampusConversationMemoryService.Instance.ResetConversationContextOnly();

        lastResult = null;
        resultView?.Clear();

        CampusAIUiRestoreStore.Clear();

        ClearSuggestionChips();
        RefreshActiveContextUi();
        SetSuggestionsExpanded(false, false);
        SaveConversationState();
    }
}