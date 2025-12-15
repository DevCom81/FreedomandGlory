[System.Serializable]
public class InventoryItem
{
    public string id;
    public int quantity;

    public InventoryItem(string id, int quantity)
    {
        this.id = id;
        this.quantity = quantity;
    }
}
