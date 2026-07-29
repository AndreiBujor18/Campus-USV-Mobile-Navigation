using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CampusAIActionDispatcher
{
    readonly CampusKnowledgeBase knowledgeBase;

    public CampusAIActionDispatcher(CampusKnowledgeBase knowledgeBase)
    {
        this.knowledgeBase = knowledgeBase ?? throw new ArgumentNullException(nameof(knowledgeBase));
        this.knowledgeBase.Initialize();
    }

    public bool Dispatch(CampusAIIntentResult result, CampusAIActionType requestedAction, out string statusMessage)
    {
        statusMessage = string.Empty;

        if (result == null)
        {
            statusMessage = "Rezultatul AI este null.";
            return false;
        }

        if (requestedAction == CampusAIActionType.None)
        {
            statusMessage = "Nu a fost cerută nicio acțiune.";
            return false;
        }

        if (!result.HasAction(requestedAction))
        {
            statusMessage = $"Acțiunea {requestedAction} nu este permisă pentru acest rezultat.";
            return false;
        }

        if (requestedAction == CampusAIActionType.AskClarification)
        {
            statusMessage = "Rezultatul cere clarificare, nu executare directă.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(result.targetEntityId))
        {
            statusMessage = "Nu există targetEntityId în rezultat.";
            return false;
        }

        CampusEntity entity = knowledgeBase.FindById(result.targetEntityId);
        if (entity == null)
        {
            statusMessage = $"Entitatea '{result.targetEntityId}' nu există în knowledge base.";
            return false;
        }

        switch (requestedAction)
        {
            case CampusAIActionType.ShowOnMap:
                if (!entity.canShowOnMap)
                {
                    statusMessage = $"{entity.displayName} nu poate fi afișat pe hartă.";
                    return false;
                }

                QueuePendingAndOpenHarta2D(entity, CampusAIActionType.ShowOnMap);
                statusMessage = $"Se afișează pe hartă: {entity.displayName}";
                return true;

            case CampusAIActionType.StartNavigation:
                if (!entity.canStartNavigation)
                {
                    statusMessage = $"{entity.displayName} nu permite pornirea navigației.";
                    return false;
                }

                QueuePendingAndOpenHarta2D(entity, CampusAIActionType.StartNavigation);
                statusMessage = $"Se pornește fluxul de navigație pentru: {entity.displayName}";
                return true;

            default:
                statusMessage = $"Acțiunea {requestedAction} nu este gestionată de dispatcher.";
                return false;
        }
    }

    void QueuePendingAndOpenHarta2D(CampusEntity entity, CampusAIActionType actionType)
    {
        CampusAIPendingActionStore.Set(
            targetEntityId: entity.id,
            destinationLabel: entity.destinationLabel,
            actionType: actionType,
            debugMessage: $"[CampusAI] Pending {actionType} pentru '{entity.displayName}'"
        );

        CampusAIReturnStateStore.RequestReturnToAI();

        string activeScene = SceneManager.GetActiveScene().name;

        if (string.Equals(activeScene, "Harta2D", StringComparison.OrdinalIgnoreCase))
        {
            CampusAIMapBridge.TryApplyPendingAction();
            return;
        }

        LoadHarta2DWithFade();
    }

    void LoadHarta2DWithFade()
    {
        if (SceneFader.Instance != null)
            SceneFader.Instance.FadeToScene("Harta2D");
        else
            SceneManager.LoadScene("Harta2D");
    }
}