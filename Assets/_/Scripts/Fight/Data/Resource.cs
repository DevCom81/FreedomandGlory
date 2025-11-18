using UnityEngine;

namespace Fight
{
    [CreateAssetMenu(fileName = "Resource", menuName = "Pillow / Resource", order = 0)]
    public class Resource : ScriptableObject
    {
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public Sprite Icon { get; private set; }
    }
}