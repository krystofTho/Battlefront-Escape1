using UnityEngine;
using System.Collections;

public class Target : MonoBehaviour
{
    [SerializeField] private float health, maxHealth = 50f;
    [SerializeField] private HP_Bar healthBar;
    [SerializeField] private Animator animator;
    [SerializeField] private Transform crosshair; // Crosshair, který bude zvìtšen
    [SerializeField] private float crosshairSizeMultiplier = 1.5f; // Kolikrát se zvìtší crosshair
    [SerializeField] private float crosshairShrinkSpeed = 0.1f; 

    private bool isDead = false;

    // Definice události pro smrt nepøítele
    public delegate void DeathAction(Target target);
    public event DeathAction OnDeath;

    private void Start()
    {
        if (healthBar == null)
        {
            Debug.LogError("HP_Bar není pøiøazen! Ujistìte se, že je správnì propojen v inspektoru.");
            return;
        }

        if (animator == null)
        {
            Debug.LogError("Animator není pøiøazen! Ujistìte se, že je správnì propojen v inspektoru.");
            return;
        }

        health = maxHealth;
        healthBar.UpdateHealthBar(health, maxHealth);

        int dieLayerIndex = animator.GetLayerIndex("DieLayer");
        animator.SetLayerWeight(dieLayerIndex, 0);
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;
        if (healthBar == null)
        {
            return;
        }
        health -= amount;
        health = Mathf.Clamp(health, 0, maxHealth);
        healthBar.UpdateHealthBar(health, maxHealth);
        if (health <= 0 && !isDead)
        {
            Die();
        }

        // Zvýšení a zmenšení crosshairu pøi zásahu
        StartCoroutine(AnimateCrosshair());
    }

    void Die()
    {
        isDead = true;

        int dieLayerIndex = animator.GetLayerIndex("DieLayer");
        animator.SetLayerWeight(dieLayerIndex, 1);
        animator.SetTrigger("Die");
        if (healthBar != null)
        {
            healthBar.gameObject.SetActive(false);
        }
        float animationLength = animator.GetCurrentAnimatorStateInfo(dieLayerIndex).length;
        Destroy(gameObject, animationLength);

        OnDeath?.Invoke(this);
    }

    // Coroutine pro zvìtšení a následné zmenšení crosshairu
    private IEnumerator AnimateCrosshair()
    {
        // Zvìtšit crosshair
        Vector3 originalScale = crosshair.localScale;
        crosshair.localScale = originalScale * crosshairSizeMultiplier;

        // Èekání krátkou dobu než ho vrátíme zpìt
        yield return new WaitForSeconds(crosshairShrinkSpeed);

        // Vrátit zpìt do pùvodní velikosti
        crosshair.localScale = originalScale;
    }
}
