using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class SkillManager : MonoBehaviour
{
    private void OnEnable()
    {
        SkillSlot.OnAbilityPointSpent += HandleAbilityPointSpent;
    }

    private void OnDisable()
    {
        SkillSlot.OnAbilityPointSpent -= HandleAbilityPointSpent;
    }

    private void HandleAbilityPointSpent(SkillSlot slot)
    {
        string skillName = slot.skillSO.skillName;
        switch (skillName)
        {
            case "Max Health Boost":
                StatsManager.instance.UpdateMaxHealth(1);
                break;

            // case "Max Broken Boost":
            //     StatsManager.Instance.UpdateMaxHealth(1);
            //     break;

            // case "Max Toxic Boost":
            //     StatsManager.Instance.UpdateMaxHealth(1);
            //     break;

            // case "Max Fire Boost":
            //     StatsManager.Instance.UpdateMaxHealth(1);
            //     break;

            // case "Max Ice Boost":
            //     StatsManager.Instance.UpdateMaxHealth(1);
            //     break;

            // case "Max Thunder Boost":
            //     StatsManager.Instance.UpdateMaxHealth(1);
            //     break;

            default:
                Debug.LogWarning("Unknown skill: " + skillName);
                break;
        }
    }
}

