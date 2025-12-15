using System;
using Jukey17Games.Utilities.EditorSheetView.Runtime;
using UnityEngine;

namespace EditorSheetViewExamples.Runtime
{
    public enum ExampleEnum
    {
        Foo,
        Bar,
        Baz,
    }

    [Serializable]
    public sealed class ExampleData
    {
        [SerializeField, SheetViewUseMember, Tooltip("Tooltip")] private int id;
        [SerializeField, SheetViewUseMember] private string key;
        [SerializeField, SheetViewUseMember] private ExampleEnum enumValue;
        [SerializeField, SheetViewUseMember] private float floatValue;
        [SerializeField, SheetViewUseMember] private Vector4 vector4Value;

        public int ID => id;

        public string Key => key;

        public ExampleEnum EnumValue => enumValue;

        public float FloatValue => floatValue;
        
        public Vector4 Vector4Value => vector4Value;

        public ExampleData(int id, string key, ExampleEnum enumValue, float floatValue, Vector4 vector4Value)
        {
            this.id = id;
            this.key = key;
            this.enumValue = enumValue;
            this.floatValue = floatValue;
            this.vector4Value = vector4Value;
        }
    }

    [Serializable]
    public sealed class ExampleDataList
    {
        [SerializeField] private ExampleData[] rows;

        public ExampleData[] Rows => rows;

        public ExampleDataList(ExampleData[] rows)
        {
            this.rows = rows;
        }

        public static ExampleDataList FromJson(string json)
        {
            return JsonUtility.FromJson<ExampleDataList>(json);
        }

        public string ToJson()
        {
            return JsonUtility.ToJson(this);
        }
    }
}
