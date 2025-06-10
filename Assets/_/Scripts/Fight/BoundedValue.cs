using System;
using NaughtyAttributes;
using UnityEngine;

namespace Fight
{
    [Serializable]
    public class BoundedValue
    {
        [field: SerializeField, ReadOnly] public float Value { get; private set; }
        [field: SerializeField, ReadOnly] public float Min { get; private set; }
        [field: SerializeField, ReadOnly] public float Max { get; private set; }

        public BoundedValue(float min, float max, float defaultValue = 0)
        {
            Min = min;
            Max = max;
            Value = defaultValue;
        }

        public void SetValue(float value)
        {
            Value = Mathf.Clamp(value, Min, Max);
        }

        public void IncreaseValue(float value)
        {
            SetValue(Value + value);
        }

        public void DecreaseValue(float value)
        {
            SetValue(Value - value);
        }

        public void SetMax(float max)
        {
            if (max < Min)
                throw new System.ArgumentException($"Max value {max} cannot be less than Min value {Min}.");
            Max = max;
            SetValue(Value);
        }
    }
}