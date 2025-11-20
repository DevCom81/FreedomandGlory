using System;
using System.Collections.Generic;
using UnityEngine;

namespace Fight
{
    [CreateAssetMenu(fileName = "Resource", menuName = "Pillow / Resource", order = 0)]
    public class Resource : ScriptableObject
    {
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: SerializeField] public ResourceType Type { get; private set; }
    }

    public static class ResourceUtils
    {
        private static Dictionary<ResourceType, Resource> resourceDictionary;

        public static Resource GetResource(ResourceType type)
        {
            if (resourceDictionary == null)
            {
                LoadResources();
            }
            resourceDictionary.TryGetValue(type, out Resource resource);
            return resource;
        }

        private static void LoadResources()
        {
            resourceDictionary = new Dictionary<ResourceType, Resource>();
            Resource[] resources = Resources.LoadAll<Resource>("ResourcesSO");
            foreach (var resource in resources)
            {
                if (!resourceDictionary.ContainsKey(resource.Type))
                {
                    Debug.Log($"Loaded resource: {resource.Name} of type {resource.Type}");
                    resourceDictionary.Add(resource.Type, resource);
                }
            }
        }
    }
}