// Assets/_Scripts/UI/Journal/PageData.cs
using System;

[Serializable]
public class PageData
{
    // Champ attendu par JournalPageManager : "type"
    public PageType type;

    public string title;
    public string description;

    // Champs spécifiques utilisés par JournalPageManager
    public OfficerData officer;        // pour PageType.Officer
    public NarrationEvent narrEvent;   // pour PageType.LogNarration
    public CombatResult combat;        // pour PageType.LogCombat
}
