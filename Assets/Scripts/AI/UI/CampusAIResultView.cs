using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CampusAIResultView : MonoBehaviour
{
    [Header("Roots")]
    [SerializeField] Transform dynamicActionsRoot;
    [SerializeField] Transform clarificationOptionsRoot;

    [Header("Prefab")]
    [SerializeField] Button buttonPrefab;

    readonly List<GameObject> spawnedObjects = new();

    public void Clear()
    {
        for (int i = 0; i < spawnedObjects.Count; i++)
        {
            if (spawnedObjects[i] != null)
                Destroy(spawnedObjects[i]);
        }

        spawnedObjects.Clear();

        SetRootVisible(dynamicActionsRoot, false);
        SetRootVisible(clarificationOptionsRoot, false);
    }

    public void Render(
        CampusAIIntentResult result,
        Action<CampusAIActionType> onActionClicked,
        Action<string> onClarificationClicked)
    {
        Clear();

        if (result == null)
            return;

        if (result.requiresClarification)
        {
            RenderClarifications(result, onClarificationClicked);
            return;
        }

        RenderActions(result, onActionClicked);
    }

    void RenderActions(CampusAIIntentResult result, Action<CampusAIActionType> onActionClicked)
    {
        if (dynamicActionsRoot == null || buttonPrefab == null || result.allowedActions == null)
            return;

        bool hasVisibleActions = false;

        for (int i = 0; i < result.allowedActions.Length; i++)
        {
            CampusAIActionType action = result.allowedActions[i];

            if (!ShouldRenderAction(action))
                continue;

            hasVisibleActions = true;

            Button btn = Instantiate(buttonPrefab, dynamicActionsRoot);
            spawnedObjects.Add(btn.gameObject);

            SetButtonLabel(btn, GetActionLabel(action));

            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() =>
            {
                onActionClicked?.Invoke(action);
            });
        }

        SetRootVisible(dynamicActionsRoot, hasVisibleActions);
    }

    void RenderClarifications(CampusAIIntentResult result, Action<string> onClarificationClicked)
    {
        if (clarificationOptionsRoot == null || buttonPrefab == null || result.clarificationOptions == null)
            return;

        bool hasOptions = false;

        for (int i = 0; i < result.clarificationOptions.Length; i++)
        {
            string option = result.clarificationOptions[i];

            if (string.IsNullOrWhiteSpace(option))
                continue;

            hasOptions = true;

            Button btn = Instantiate(buttonPrefab, clarificationOptionsRoot);
            spawnedObjects.Add(btn.gameObject);

            SetButtonLabel(btn, CampusAITexts.LocalizeCandidateLabel(option));

            string captured = option;
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() =>
            {
                onClarificationClicked?.Invoke(captured);
            });
        }

        SetRootVisible(clarificationOptionsRoot, hasOptions);
    }

    bool ShouldRenderAction(CampusAIActionType action)
    {
        return action == CampusAIActionType.ShowOnMap ||
               action == CampusAIActionType.StartNavigation;
    }

    string GetActionLabel(CampusAIActionType action)
    {
        switch (action)
        {
            case CampusAIActionType.ShowOnMap:
                return CampusAITexts.ShowOnMap;

            case CampusAIActionType.StartNavigation:
                return CampusAITexts.StartNavigation;

            default:
                return action.ToString();
        }
    }

    void SetButtonLabel(Button btn, string text)
    {
        if (btn == null)
            return;

        TMP_Text tmp = btn.GetComponentInChildren<TMP_Text>(true);
        if (tmp != null)
            tmp.text = text;
    }

    void SetRootVisible(Transform root, bool visible)
    {
        if (root != null)
            root.gameObject.SetActive(visible);
    }
}