using UnityEngine;
using System.Collections.Generic;

public class SkillManager : MonoBehaviour
{
    public static SkillManager instance;

    // 플레이어 스탯
    public float attackDamageBonus = 0f;
    public float speedBonus = 0f;
    public float dashCooldownBonus = 0f;
    public float maxHealthBonus = 0f;
    public float attackRangeBonus = 0f;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ApplySkill(SkillType skillType)
    {
        switch (skillType)
        {
            case SkillType.AttackUp:
                attackDamageBonus += 10f;
                Debug.Log("스킬 적용: 공격력 +" + attackDamageBonus);
                break;
            case SkillType.SpeedUp:
                speedBonus += 1f;
                Debug.Log("스킬 적용: 이동속도 +" + speedBonus);
                break;
            case SkillType.DashCooldown:
                dashCooldownBonus += 0.2f;
                Debug.Log("스킬 적용: 대시 쿨타임 -" + dashCooldownBonus);
                break;
            case SkillType.HealthUp:
                maxHealthBonus += 20f;
                Debug.Log("스킬 적용: 최대 체력 +" + maxHealthBonus);
                break;
            case SkillType.AttackRange:
                attackRangeBonus += 0.3f;
                Debug.Log("스킬 적용: 공격 범위 +" + attackRangeBonus);
                break;
        }
    }
}