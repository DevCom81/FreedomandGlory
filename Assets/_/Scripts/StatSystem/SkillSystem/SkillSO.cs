using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Skill", menuName = "Stat System/Skill")]
public class SkillSO : ScriptableObject
{
    public ESkill skill;
    public string skillName;
    [TextArea(3, 10)]
    public string skillPassiveDescription;
    [TextArea(3, 10)]
    public string skillActiveDescription;
    public Sprite skillIcon;
}
