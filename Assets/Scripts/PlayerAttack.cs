using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public float attackDamage = 50f;
    public float attackRange = 1.5f;
    public float attackCooldown = 0.5f;
    private float lastAttackTime;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                Attack();
                lastAttackTime = Time.time;
            }
        }
    }

    void Attack()
    {
        // 스킬 보너스 적용
        float totalDamage = attackDamage;
        float totalRange = attackRange;

        if (SkillManager.instance != null)
        {
            totalDamage += SkillManager.instance.attackDamageBonus;
            totalRange += SkillManager.instance.attackRangeBonus;
        }
        Debug.Log("현재 공격력: " + totalDamage + " / 공격 범위: " + totalRange); // ← 추가

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position, totalRange);

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                hit.GetComponent<EnemyHealth>()?.TakeDamage(totalDamage);
                Debug.Log("공격 적중! 데미지: " + totalDamage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}