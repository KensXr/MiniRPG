using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScreen : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private GameObject panel;
    [SerializeField] private Behaviour cameraInput;

    void Start()
    {
        playerHealth.OnDeath += HandlePlayerDeath;
    }

    private void HandlePlayerDeath()
    {
        Invoke(nameof(ShowPanel), 2f);                         // ShowPanel dentro de 2 segundos
    }

    private void ShowPanel()
    {
        panel.SetActive(true);                       // mostrar el panel
        Cursor.lockState = CursorLockMode.None;       // liberar el ratón
        cameraInput.enabled = false;                         // desactivar la cámara
    }

    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);                         // recargar la escena
    }
}