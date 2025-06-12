using System;
using NaughtyAttributes;
using UnityEngine;

namespace Fight
{
    [Serializable]
    public class BoundedValue
    {
        [field: SerializeField, ProgressBar(nameof(_max), EColor.Indigo), AllowNesting] public float Value { get; private set; }
        private float _min;
        private float _max;
        public float Min => _min;
        public float Max => _max;

        public BoundedValue(float min, float max, float defaultValue = 0)
        {
            _min = min;
            _max = max;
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
            _max = max;
            SetValue(Value);
        }
    }
}