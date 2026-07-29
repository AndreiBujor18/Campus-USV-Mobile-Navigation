using UnityEngine;

public class OpenUrlButton : MonoBehaviour
{
    [SerializeField] string url = "https://usv.ro/";

    public void OpenUrl()
    {
        if (string.IsNullOrWhiteSpace(url))
            return;

        Application.OpenURL(url);
    }
}