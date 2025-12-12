[System.Serializable]
public class OfficerData
{
    public string OfficerName;

    // Stats principales
    public int Strength;
    public int Agility;
    public int Intelligence;
    public int Charisma;

    // Talent passif de l’officier
    public string PassiveSkillName;
    public string PassiveSkillDescription;

    // Optionnel : portrait ou 3D preview
    public UnityEngine.Sprite Portrait;
}
