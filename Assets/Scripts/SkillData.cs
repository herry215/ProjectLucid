using UnityEngine;

[System.Serializable]
public class SkillData
{
    public string skillName;
    public string description;
    public SkillType skillType;
}

public enum SkillType
{
    AttackUp,      // 공격력 증가
    SpeedUp,       // 이동속도 증가
    DashCooldown,  // 대시 쿨타임 감소
    HealthUp,      // 최대 체력 증가
    AttackRange,   // 공격 범위 증가
}
