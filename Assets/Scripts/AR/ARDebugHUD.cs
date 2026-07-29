using UnityEngine;
using TMPro;
using UnityEngine.XR.ARFoundation;

public class ARDebugHUD : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI stateText;

    void Update()
    {
        stateText.text = $"ARSession: {ARSession.state}";
    }
}
