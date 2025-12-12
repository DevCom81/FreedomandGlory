[System.Serializable]
public class PageData
{
    public enum PageType
    {
        ShipStats,
        Inventory,
        Officer,
        NarrationSummary,
        CombatSummary
    }

    public PageType Type;
    public string Title;
    public string Description;

    public object Payload; // Contenu spécifique selon la page
}
