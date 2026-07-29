using UnityEngine;
using UnityEngine.UI;

public class DebugPanelTester : MonoBehaviour
{
    [SerializeField] GameObject panelRoot;   // aici tragi panoul tău
    [SerializeField] KeyCode showKey = KeyCode.P;

    void Update()
    {
        if (Input.GetKeyDown(showKey))
        {
            ForceShow(panelRoot);
        }
    }

    void ForceShow(GameObject go)
    {
        if (go == null)
        {
            Debug.LogError("panelRoot este NULL.");
            return;
        }

        // activează tot lanțul de părinți
        Transform t = go.transform;
        while (t != null)
        {
            t.gameObject.SetActive(true);
            t = t.parent;
        }

        // pune panoul ultimul în canvas, ca să fie deasupra
        go.transform.SetAsLastSibling();

        // dacă are RectTransform, îl readuce în centru
        RectTransform rt = go.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.localScale = Vector3.one;
            rt.sizeDelta = new Vector2(600, 300); // doar pentru test
        }

        // dacă are CanvasGroup, îl face vizibil
        CanvasGroup cg = go.GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.alpha = 1f;
            cg.interactable = true;
            cg.blocksRaycasts = true;
        }

        // dacă obiectul are chiar Canvas separat
        Canvas c = go.GetComponent<Canvas>();
        if (c != null)
        {
            c.enabled = true;
            c.overrideSorting = true;
            c.sortingOrder = 999;
        }

        Image img = go.GetComponent<Image>();
        if (img != null)
        {
            img.enabled = true;
        }

        Debug.Log("Panoul a fost forțat să apară: " + go.name);
    }
}