using System;
using UnityEngine;

namespace Fight
{
    [Serializable]
    public class Second
    {
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public DataSecond Data { get; private set; }
        [field: SerializeField] public Resource Resource { get; private set; }

        public Second(string name)
        {
            Name = name;
            Resource = null;
        }

        public void SetResource(Resource resource)
        {
            Resource = resource ?? throw new ArgumentNullException(nameof(resource));
        }

        public Resource UseResource()
        {
            if (Resource == null)
            {
                throw new InvalidOperationException("Requirement is not set.");
            }

            return (Resource, Resource = null).Resource;
        }
    }
}