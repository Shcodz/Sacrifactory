using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using static UnityEngine.Rendering.BoolParameter;
using System.Collections;

public class BlackHole : MonoBehaviour
{
    [Header("Pull Settings")]
    public float pullRange = 5f;
    public float pullForce = 50f;
    public float destroyDistance = 1f;
    public LayerMask grabbableMask;

    [Header("UI Settings")]
    public string itemCountName = "Item Count";
    private TMP_Text tmpText;

    [Header("Dialog System")]
    public DialogSystem dialogSystem;

    private int objectsConsumed = 0;
    private bool startDialogShown = false;

    void Start()
    {
        // Find UI TMP text
        GameObject tmpObj = GameObject.Find(itemCountName);
        if (tmpObj != null)
        {
            tmpText = tmpObj.GetComponent<TMP_Text>();
            if (tmpText == null)
                Debug.LogError("TMP_Text missing on " + itemCountName);
        }
        else
        {
            Debug.LogError("GameObject '" + itemCountName + "' not found!");
        }

        UpdateItemCountUI();
        ShowStartDialog();

        }

    void FixedUpdate()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, pullRange, grabbableMask);

        foreach (Collider hit in hits)
        {
            Rigidbody rb = hit.attachedRigidbody;
            if (rb != null)
            {
                // Pull toward hole
                Vector3 direction = (transform.position - rb.position).normalized;
                rb.AddForce(direction * pullForce);

                float distance = Vector3.Distance(transform.position, rb.position);
                if (distance <= destroyDistance)
                {
                    HandleItemConsumed(rb.gameObject);
                }
            }
        }
    }


    private void HandleItemConsumed(GameObject item)
    {
        string itemName = item.name;

        // Check for special items by name
        if (itemName.Contains("Photo"))
        {
            if (dialogSystem != null)
                dialogSystem.ShowDialog("The HOLE whispers: So you know...");

                int currentIndex = SceneManager.GetActiveScene().buildIndex;
                int nextIndex = currentIndex + 1;

            StartCoroutine(LoadNextSceneWithDelay(5f));

            SceneManager.LoadScene(nextIndex);
            
        }
        else if (itemName.Contains("Skull"))
        {
            if (dialogSystem != null)
                dialogSystem.ShowDialog("A chill runs down your spine...");
        }
        else
        {
            // Normal items
            objectsConsumed++;
            UpdateItemCountUI();
        }

        Destroy(item);
    }

    private void UpdateItemCountUI()
    {
        if (tmpText == null) return;

        string textToShow = objectsConsumed == 0 ? "Sacrificed Items: ???" :
                                                      "Sacrificed Items: " + objectsConsumed.ToString("D3");
        tmpText.text = textToShow;

        if (dialogSystem != null)
        {
            if (objectsConsumed == 1)
                dialogSystem.ShowDialog("It seems pleased?");
            else if (objectsConsumed == 2)
                dialogSystem.ShowDialog("I must keep going...");
            else if (objectsConsumed == 3)
                dialogSystem.ShowDialog("Something is happening...");
        }
    }

    private void ShowStartDialog()
    {
        if (!startDialogShown && dialogSystem != null)
        {
            dialogSystem.ShowDialog("How did I end up here? .... Must find the HOLE");
            startDialogShown = true;
        }
    }

    private IEnumerator LoadNextSceneWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        if (nextIndex >= SceneManager.sceneCountInBuildSettings)
            nextIndex = 0; // optional: loop back

        SceneManager.LoadScene(nextIndex);
    }

}
