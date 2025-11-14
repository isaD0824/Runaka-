using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public static UIController instance;

    [Header("Hearts")]
    public Image heart1, heart2, heart3;
    public Sprite heartFull, heartHalf, heartEmpty;

    [Header("Gem UI")]
    public TMPro.TextMeshProUGUI gemText;

    private void Awake()
    {
        instance = this;
        Debug.Log("UIController awake en " + gameObject.name);
    }

    private void Start()
    {
        // Asegura que se inicializa correctamente
        UpdateHealthDisplay();
        UpdateGemCount();
    }

    public void UpdateHealthDisplay()
    {
        // Verificación de seguridad
        if (PlayerHealthController.instance == null)
        {
            Debug.LogWarning("⚠️ PlayerHealthController.instance es null. No se puede actualizar la UI de vida todavía.");
            return;
        }

        int health = PlayerHealthController.instance.currentHealth;

        switch (health)
        {
            case 6:
                heart1.sprite = heartFull;
                heart2.sprite = heartFull;
                heart3.sprite = heartFull;
                break;

            case 5:
                heart1.sprite = heartFull;
                heart2.sprite = heartFull;
                heart3.sprite = heartHalf;
                break;

            case 4:
                heart1.sprite = heartFull;
                heart2.sprite = heartFull;
                heart3.sprite = heartEmpty;
                break;

            case 3:
                heart1.sprite = heartFull;
                heart2.sprite = heartHalf;
                heart3.sprite = heartEmpty;
                break;

            case 2:
                heart1.sprite = heartFull;
                heart2.sprite = heartEmpty;
                heart3.sprite = heartEmpty;
                break;

            case 1:
                heart1.sprite = heartHalf;
                heart2.sprite = heartEmpty;
                heart3.sprite = heartEmpty;
                break;

            default:
                heart1.sprite = heartEmpty;
                heart2.sprite = heartEmpty;
                heart3.sprite = heartEmpty;
                break;
        }
    }

    public void UpdateGemCount()
    {
        if (gemText == null)
        {
            Debug.LogWarning("⚠️ gemText no está asignado en el UIController.");
            return;
        }

        if (LevelManager.instance != null)
        {
            gemText.text = LevelManager.instance.gemsCollected.ToString();
        }
    }
}
