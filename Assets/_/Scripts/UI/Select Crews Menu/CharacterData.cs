using UnityEngine;

[CreateAssetMenu(menuName = "Crew/CharacterData")]
public class CharacterData : ScriptableObject
{
    public string characterID;
    public GameObject prefab;
    public Sprite portrait;
    public string displayName;

    [TextArea]
    public string specialAbilityDescription;
}
