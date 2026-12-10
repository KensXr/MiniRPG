using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Health playerHealth;   // arrastra el Player
    [SerializeField] private Image fillImage;       // arrastra HealthBarFill

    void Start()
    {
        playerHealth.OnHealthChanged += UpdateBar;      // suscribirse: "cuando cambie la vida, llama a UpdateBar"
        UpdateBar();                          // llamarlo una vez para que empiece llena

    }

    private void UpdateBar()
    {
        fillImage.fillAmount = playerHealth.HealthPercent;   // la propiedad de relleno = el porcentaje de vida
    }
}