using UnityEngine;

[System.Serializable]
public class OfficerData
{
    [Header("Identity")]
    public string officerName;
    public Sprite portrait;

    [Header("Stats")]
    public float strength;
    public float agility;
    public float accuracy;
    public float intelligence;

    [Header("Mood (0–10)")]
    public float mood = 5f; // utilisé pour la MoodBar dans le journal
}
