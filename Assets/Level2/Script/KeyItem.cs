
using UnityEngine;

public class KeyItem : MonoBehaviour
{
    [Header("Key Identification")]
    public string keyID = "RustKey";

    [Header("UI & Hand Slot")]
    public GameObject pressE_UI;
    public Transform playerHandSlot;

    private bool playerIsClose = false;
    private bool isCollected = false;

    void Start()
    {
        // Reset key status for testing
        PlayerPrefs.SetInt(keyID, 0);
        PlayerPrefs.Save();

        // Hide UI at the beginning
        if (pressE_UI != null)
        {
            pressE_UI.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player"))
        {
            playerIsClose = true;

            if (pressE_UI != null)
            {
                pressE_UI.SetActive(true);
            }

            Debug.Log("Player is near the Key!");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsClose = false;

            if (pressE_UI != null)
            {
                pressE_UI.SetActive(false);
            }
        }
    }

    void Update()
    {
        if (playerIsClose && !isCollected && Input.GetKeyDown(KeyCode.E))
        {
            PickUpKey();
        }
    }

    void PickUpKey()
    {
        isCollected = true;

        // Save key status
        PlayerPrefs.SetInt(keyID, 1);
        PlayerPrefs.Save();

        if (pressE_UI != null)
        {
            pressE_UI.SetActive(false);
        }

        Debug.Log("Key collected successfully!");

        if (playerHandSlot != null)
        {
            Collider col = GetComponent<Collider>();

            if (col != null)
            {
                col.enabled = false;
            }

            transform.SetParent(playerHandSlot);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one * 0.5f;
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
