using System;
using UnityEngine;

namespace Fight
{
    [Serializable]
    public class Second
    {
        [field: SerializeField] public SecondData Data { get; private set; }
        [field: SerializeField] public Resource Resource { get; private set; }

        public event Action<Resource> ResourceSet;

        public Second(SecondData data)
        {
            Data = data;
            Resource = null;
        }

        public void SetResource(Resource resource)
        {
            Resource = resource ?? throw new ArgumentNullException(nameof(resource));
            ResourceSet?.Invoke(Resource);
        }

        public Resource UseResource()
        {
            if (Resource == null)
            {
                throw new InvalidOperationException("Requirement is not set.");
            }

            ResourceSet?.Invoke(null);
            return (Resource, Resource = null).Resource;
        }
    }
}