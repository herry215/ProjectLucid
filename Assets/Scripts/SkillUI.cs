using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillUI : MonoBehaviour
{
    public static SkillUI instance;

    public GameObject skillPanel;
    public Button[] skillButtons;
    public TextMeshProUGUI[] skillNameTexts;
    public TextMeshProUGUI[] skillDescTexts;

    private SkillData[] currentSkills;

    private SkillData[] allSkills = new SkillData[]
    {
        new SkillData { skillName = "공격력", description = "Attact +10", skillType = SkillType.AttackUp },
        new SkillData { skillName = "속도", description = "Move Speed +1", skillType = SkillType.SpeedUp },
        new SkillData { skillName = "잔상", description = "Dash Cooltime -0.2초", skillType = SkillType.DashCooldown },
        new SkillData { skillName = "강해짐", description = "Max Health +20", skillType = SkillType.HealthUp },
        new SkillData { skillName = "공격범위", description = "Attact range +0.3", skillType = SkillType.AttackRange },
    };

    void Awake()
    {
        instance = this;
        skillPanel.SetActive(false);
    }

    public void ShowSkills()
    {
        skillPanel.SetActive(true);
        Time.timeScale = 0f; // 게임 일시정지

        // 랜덤 스킬 3개 선택
        currentSkills = GetRandomSkills(3);

        for (int i = 0; i < 3; i++)
        {
            skillNameTexts[i].text = currentSkills[i].skillName;
            skillDescTexts[i].text = currentSkills[i].description;

            int index = i;
            skillButtons[i].onClick.RemoveAllListeners();
            skillButtons[i].onClick.AddListener(() => SelectSkill(index));
        }
    }

    SkillData[] GetRandomSkills(int count)
    {
        List<SkillData> pool = new List<SkillData>(allSkills);
        SkillData[] result = new SkillData[count];

        for (int i = 0; i < count; i++)
        {
            int rand = Random.Range(0, pool.Count);
            result[i] = pool[rand];
            pool.RemoveAt(rand);
        }
        return result;
    }

    void SelectSkill(int index)
    {
        SkillManager.instance.ApplySkill(currentSkills[index].skillType);
        skillPanel.SetActive(false);
        Time.timeScale = 1f; // 게임 재개
    }
}
