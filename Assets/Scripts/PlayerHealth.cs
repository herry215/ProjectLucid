using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;
    public float invincibleTime = 1f;
    private float lastHitTime;
    public Slider healthBar;
    private PlayerMovement playerMovement;

    void Start()
    {
        // 스킬 보너스 적용
        if (SkillManager.instance != null)
            maxHealth += SkillManager.instance.maxHealthBonus;

        currentHealth = maxHealth;
        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;
        playerMovement = GetComponent<PlayerMovement>();

        Debug.Log("현재 최대 체력: " + maxHealth); // ← 추가

    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (playerMovement.isDashing) return;

            if (Time.time >= lastHitTime + invincibleTime)
            {
                TakeDamage(10f);
                lastHitTime = Time.time;
            }
        }
    }

    void TakeDamage(float damage)
    {
        currentHealth -= damage;
        healthBar.value = currentHealth;

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        SceneManager.LoadScene("GameOverScene");
    }
}