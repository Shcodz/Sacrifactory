using UnityEngine;
using TMPro;
using System.Collections;

public class DialogSystem : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialogPanel;   // The panel GameObject (assign in inspector)
    public TMP_Text dialogText;      // The TMP Text child
    public float displayTime = 3f;   // Time to display dialog

    private void Start()
    {
        // Optional: hide panel initially
        if (dialogPanel != null)
            dialogPanel.SetActive(false);

        // Example: show initial dialog
        ShowDialog("How did I end up here? .... Must find the HOLE");
    }

    public void ShowDialog(string message)
    {
        StopAllCoroutines();
        StartCoroutine(DisplayDialog(message));
    }

    private IEnumerator DisplayDialog(string message)
    {
        if (dialogPanel != null)
            dialogPanel.SetActive(true);  // Activate panel

        if (dialogText != null)
            dialogText.text = message;

        yield return new WaitForSeconds(displayTime);

        if (dialogPanel != null)
            dialogPanel.SetActive(false); // Hide panel after display
    }
}
