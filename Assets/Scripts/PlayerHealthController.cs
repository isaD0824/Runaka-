using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealthController : MonoBehaviour
{
    public static PlayerHealthController instance;

    [Header("Health")]
    public int currentHealth;
    public int maxHealth = 6;

    [Header("Invincibility")]
    public float invincibleLength = 1f;
    private float invincibleCounter;

    [Header("Components")]
    private SpriteRenderer sr;
    public GameObject deathEffect;

    private void Awake()
    {
        // Singleton seguro: evita duplicados
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    private IEnumerator Start()
    {
        sr = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;

        // Espera a que el UIController esté disponible
        yield return new WaitUntil(() => UIController.instance != null);

        // Actualiza la UI al iniciar
        UIController.instance.UpdateHealthDisplay();
    }

    private void Update()
    {
        if (invincibleCounter > 0)
        {
            invincibleCounter -= Time.deltaTime;

            if (invincibleCounter <= 0 && sr != null)
            {
                sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1f);
            }
        }
    }

    public void DealDamage()
    {
        if (invincibleCounter > 0) return;

        currentHealth--;
        PlayerController.instance.anim.SetTrigger("Hurt");

        AudioManager.instance.PlaySFX(1);

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Instantiate(deathEffect, transform.position, transform.rotation);

            AudioManager.instance.PlaySFX(4);

            LevelManager.instance.RespawnPlayer();
        }
        else
        {
            invincibleCounter = invincibleLength;
            if (sr != null)
                sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 0.5f);

            PlayerController.instance.Knockback();
        }

        // Solo actualiza la UI si está lista
        if (UIController.instance != null)
        {
            UIController.instance.UpdateHealthDisplay();
        }
        else
        {
            Debug.LogWarning("⚠️ UIController.instance es null al intentar actualizar la vida (DealDamage).");
        }
    }

    public void HealPlayer()
    {
        currentHealth++;
        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        // Solo actualiza la UI si está lista
        if (UIController.instance != null)
        {
            UIController.instance.UpdateHealthDisplay();
        }
        else
        {
            Debug.LogWarning("⚠️ UIController.instance es null al intentar actualizar la vida (HealPlayer).");
        }
    }
}