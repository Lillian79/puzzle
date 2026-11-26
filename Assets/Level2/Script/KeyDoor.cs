
using UnityEngine;
using System.Collections;

public class KeyDoor : MonoBehaviour
{
    [Header("Key Settings")]
    public string requiredKeyID = "RustKey";
    public GameObject doorVisual;
    public Material unlockedMaterial;

    [Header("UI Pop-Up Panel")]
    public GameObject keyPromptPanel;

    private bool isOpened = false;

    void Start()
    {
        // Hide notification at the beginning
        if (keyPromptPanel != null)
        {
            keyPromptPanel.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isOpened) return;

        if (other.CompareTag("Player"))
        {
            int hasKey = PlayerPrefs.GetInt(requiredKeyID, 0);

            if (hasKey == 1)
            {
                Debug.Log("Key matched! Opening door.");

                isOpened = true;

                if (keyPromptPanel != null)
                {
                    keyPromptPanel.SetActive(false);
                }

                StartCoroutine(OpenDoorRoutine());
            }
            else
            {
                Debug.Log("Door locked! Showing prompt.");

                if (keyPromptPanel != null)
                {
                    keyPromptPanel.SetActive(true);
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (isOpened) return;

        if (other.CompareTag("Player"))
        {
            if (keyPromptPanel != null)
            {
                keyPromptPanel.SetActive(false);
            }
        }
    }

    private IEnumerator OpenDoorRoutine()
    {
        Collider col = GetComponent<Collider>();

        if (col != null)
        {
            col.enabled = false;
        }

        MeshRenderer renderer = doorVisual != null
            ? doorVisual.GetComponent<MeshRenderer>()
            : GetComponent<MeshRenderer>();

        if (renderer != null && unlockedMaterial != null)
        {
            renderer.material = unlockedMaterial;
        }

        float timer = 0f;

        Vector3 startPos = transform.position;
        Vector3 targetPos = startPos - new Vector3(0f, 3f, 0f);

        while (timer < 1f)
        {
            transform.position = Vector3.Lerp(
                startPos,
                targetPos,
                timer
            );

            timer += Time.deltaTime * 2.5f;

            yield return null;
        }

        transform.position = targetPos;

        gameObject.SetActive(false);
    }
}
