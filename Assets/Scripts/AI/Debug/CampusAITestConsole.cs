using UnityEngine;

public class CampusAITestConsole : MonoBehaviour
{
    [TextArea(1, 3)]
    [SerializeField] string testQuery = "Du-mă la bibliotecă";

    [SerializeField] bool autoRunOnStart = false;

    CampusKnowledgeBase knowledgeBase;
    CampusAIOrchestrator orchestrator;
    CampusAIActionDispatcher dispatcher;

    async void Start()
    {
        knowledgeBase = new CampusKnowledgeBase();
        knowledgeBase.Initialize();

        orchestrator = new CampusAIOrchestrator(
            knowledgeBase: knowledgeBase,
            provider: new MockAIProvider()
        );

        dispatcher = new CampusAIActionDispatcher(knowledgeBase);

        if (autoRunOnStart)
            await ResolveOnly();
    }

    [ContextMenu("AI Test/Resolve Only")]
    public async System.Threading.Tasks.Task ResolveOnly()
    {
        CampusAIIntentResult result = await orchestrator.ResolveAsync(testQuery);
        Debug.Log($"[CampusAITestConsole] ResolveOnly -> {result}");
        if (result != null)
            Debug.Log($"[CampusAITestConsole] Message -> {result.message}");
    }

    [ContextMenu("AI Test/Show On Map")]
    public async System.Threading.Tasks.Task ShowOnMap()
    {
        CampusAIIntentResult result = await orchestrator.ResolveAsync(testQuery);
        Debug.Log($"[CampusAITestConsole] ShowOnMap -> {result}");

        if (dispatcher.Dispatch(result, CampusAIActionType.ShowOnMap, out string status))
            Debug.Log($"[CampusAITestConsole] Dispatch OK -> {status}");
        else
            Debug.LogWarning($"[CampusAITestConsole] Dispatch FAILED -> {status}");
    }

    [ContextMenu("AI Test/Start Navigation")]
    public async System.Threading.Tasks.Task StartNavigation()
    {
        CampusAIIntentResult result = await orchestrator.ResolveAsync(testQuery);
        Debug.Log($"[CampusAITestConsole] StartNavigation -> {result}");

        if (dispatcher.Dispatch(result, CampusAIActionType.StartNavigation, out string status))
            Debug.Log($"[CampusAITestConsole] Dispatch OK -> {status}");
        else
            Debug.LogWarning($"[CampusAITestConsole] Dispatch FAILED -> {status}");
    }
}