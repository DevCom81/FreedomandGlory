using UnityEngine;

public class Selected : MonoBehaviour
{
    [field: SerializeField] public MeshRenderer MeshRenderer { get; private set; }
    [field: SerializeField] public Material MaterialOver { get; private set; }
    [field: SerializeField] public Material MaterialSelected { get; private set; }
    public bool IsOver { get; private set; }
    public bool IsSelected { get; private set; }

    void Awake()
    {
        MeshRenderer.enabled = false;
    }

    public void SetOver(bool isOver)
    {
        IsOver = isOver;
        if (IsOver)
            MeshRenderer.material = MaterialOver;
        RefreshMaterial();
    }

    public void SetSelected(bool isSelected)
    {
        IsSelected = isSelected;
        RefreshMaterial();
    }

    public void RefreshMaterial()
    {
        if (IsSelected)
            MeshRenderer.material = MaterialSelected;
        MeshRenderer.enabled = IsOver || IsSelected;
    }
}
