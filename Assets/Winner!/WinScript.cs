using UnityEngine;

public class WinScript : MonoBehaviour
{
    [SerializeField] private GameObject winText;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            winText.SetActive(true);

            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            Time.timeScale = 0.0f;
        }
    }
}
