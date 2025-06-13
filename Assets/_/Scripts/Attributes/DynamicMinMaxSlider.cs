using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field)]
public class DynamicMinMaxSliderAttribute : PropertyAttribute
{
    public string MinFieldName { get; }
    public string MaxFieldName { get; }

    public DynamicMinMaxSliderAttribute(string minFieldName, string maxFieldName)
    {
        MinFieldName = minFieldName;
        MaxFieldName = maxFieldName;
    }
}