using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    public HealthBar healthBar;
    public float regenAmountPerSecond = 5f;
    public float regenDelay = 3f;

    public GameObject gameOverPanel;
    public float voidDeathHeight = -50f;

    private bool isDead = false;
    private bool isRegenerating = false;

    private Coroutine regenCoroutine;

    void Start()
    {
        currentHealth = maxHealth;

        if (healthBar != null)
        {
            healthBar.SetSliderMax(maxHealth);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        LockCursor(true); 
    }

    void Update()
    {
        if (transform.position.y < voidDeathHeight && !isDead)
        {
            Die();
        }

        MainMenu menu = FindFirstObjectByType<MainMenu>();

        bool isPauseMenuActive = menu != null && menu.pauseMenu != null && menu.pauseMenu.activeSelf;
        bool isVictoryActive = menu != null && menu.victoryPanel != null && menu.victoryPanel.activeSelf;
        bool isGameOverActive = gameOverPanel != null && gameOverPanel.activeSelf;

        if (isGameOverActive || isPauseMenuActive || isVictoryActive)
        {
            Time.timeScale = 0f;
            UnlockCursor();
        }
        else
        {
            Time.timeScale = 1f;
            LockCursor(true);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        Debug.Log("Player Health: " + currentHealth);

        if (healthBar != null)
        {
            healthBar.SetSlider(currentHealth);
        }

        if (currentHealth <= 0 && !isDead)
        {
            Die();
        }

        if (regenCoroutine != null)
        {
            StopCoroutine(regenCoroutine);
        }
        regenCoroutine = StartCoroutine(DelayedRegen());
    }

    private void Die()
    {
        isDead = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    private IEnumerator DelayedRegen()
    {
        isRegenerating = false;
        yield return new WaitForSeconds(regenDelay);

        isRegenerating = true;
        while (currentHealth < maxHealth && isRegenerating && !isDead)
        {
            currentHealth += Mathf.CeilToInt(regenAmountPerSecond * Time.deltaTime);
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

            if (healthBar != null)
            {
                healthBar.SetSlider(currentHealth);
            }

            yield return null;
        }

        isRegenerating = false;
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
