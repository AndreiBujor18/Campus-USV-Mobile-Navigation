using UnityEngine;

public class ArrivalPanelDebug : MonoBehaviour
{
    [SerializeField] GameObject arrivedPanel;
    [SerializeField] RectTransform card;
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] KeyCode testKey = KeyCode.UpArrow;

    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(testKey))
        {
            Debug.Log("Debug key apăsată -> forțez ArrivedPanel");

            if (arrivedPanel == null)
            {
                Debug.LogError("arrivedPanel este NULL");
                return;
            }

            arrivedPanel.SetActive(true);
            arrivedPanel.transform.localScale = Vector3.one;

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
                canvasGroup.interactable = true;
                canvasGroup.blocksRaycasts = true;
            }

            if (card != null)
                card.localScale = Vector3.one;
        }
#endif
    }
}