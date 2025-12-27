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
        [SerializeField, SheetUseMember] private int id;
        [SerializeField, SheetUseMember] private string key;
        [SerializeField, SheetUseMember] private bool checkValue;
        [SerializeField, SheetUseMember] private ExampleEnum enumValue;
        [SerializeField, SheetUseMember] private float floatValue;
        [SerializeField, SheetUseMember] private Vector4 vector4Value;
        [SerializeField, SheetUseMember] private Gradient gradientValue;
        [SerializeField, SheetUseMember] private AnimationCurve curveValue;

        public int ID => id;

        public string Key => key;

        public bool CheckValue => checkValue;

        public ExampleEnum EnumValue => enumValue;

        public float FloatValue => floatValue;

        public Vector4 Vector4Value => vector4Value;

        public Gradient GradientValue => gradientValue;

        public AnimationCurve CurveValue => curveValue;

        public ExampleData(int id, string key, bool checkValue, ExampleEnum enumValue, float floatValue,
            Vector4 vector4Value, Gradient gradientValue, AnimationCurve curveValue)
        {
            this.id = id;
            this.key = key;
            this.checkValue = checkValue;
            this.enumValue = enumValue;
            this.floatValue = floatValue;
            this.vector4Value = vector4Value;
            this.gradientValue = gradientValue;
            this.curveValue = curveValue;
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
