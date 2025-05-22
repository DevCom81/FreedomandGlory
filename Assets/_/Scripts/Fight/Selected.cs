using UnityEngine;

public class Selected : MonoBehaviour
{
    [field: SerializeField] public MeshRenderer MeshRenderer { get; private set; }
    [field: SerializeField] public Material MaterialOver { get; private set; }
    [field: SerializeField] public Material MaterialSelected { get; private set; }

    void Awake()
    {
        SetEnable(false);
    }

    public void SetEnable(bool enabled)
    {
        MeshRenderer.enabled = enabled;
    }

    public void SetOver()
    {
        MeshRenderer.material = MaterialOver;
    }

    public void SetSelected()
    {
        MeshRenderer.material = MaterialSelected;
    }
}
