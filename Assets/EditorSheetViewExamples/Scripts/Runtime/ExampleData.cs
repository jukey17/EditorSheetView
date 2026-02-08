using System;
using Jukey17Games.Utilities.EditorSheetView.Runtime;
using UnityEngine;

namespace EditorSheetViewExamples.Runtime
{
    /// <summary>
    /// サンプル用の列挙値です。
    /// </summary>
    public enum ExampleEnum
    {
        /// <summary>
        /// 先頭の値です。
        /// </summary>
        Foo,
        /// <summary>
        /// 2番目の値です。
        /// </summary>
        Bar,
        /// <summary>
        /// 3番目の値です。
        /// </summary>
        Baz,
    }

    /// <summary>
    /// サンプル用の行データを表すクラスです。
    /// </summary>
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

        /// <summary>
        /// 行IDを取得します。
        /// </summary>
        public int ID => id;

        /// <summary>
        /// キー文字列を取得します。
        /// </summary>
        public string Key => key;

        /// <summary>
        /// チェック値を取得します。
        /// </summary>
        public bool CheckValue => checkValue;

        /// <summary>
        /// 列挙値を取得します。
        /// </summary>
        public ExampleEnum EnumValue => enumValue;

        /// <summary>
        /// 数値を取得します。
        /// </summary>
        public float FloatValue => floatValue;

        /// <summary>
        /// ベクトル値を取得します。
        /// </summary>
        public Vector4 Vector4Value => vector4Value;

        /// <summary>
        /// グラデーション値を取得します。
        /// </summary>
        public Gradient GradientValue => gradientValue;

        /// <summary>
        /// カーブ値を取得します。
        /// </summary>
        public AnimationCurve CurveValue => curveValue;

        /// <summary>
        /// 行データを初期化します。
        /// </summary>
        /// <param name="id">行IDです。</param>
        /// <param name="key">キー文字列です。</param>
        /// <param name="checkValue">チェック値です。</param>
        /// <param name="enumValue">列挙値です。</param>
        /// <param name="floatValue">数値です。</param>
        /// <param name="vector4Value">ベクトル値です。</param>
        /// <param name="gradientValue">グラデーション値です。</param>
        /// <param name="curveValue">カーブ値です。</param>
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

    /// <summary>
    /// <see cref="ExampleData"/> の一覧を扱うラッパーです。
    /// </summary>
    [Serializable]
    public sealed class ExampleDataList
    {
        [SerializeField] private ExampleData[] rows;

        /// <summary>
        /// 行データ配列を取得します。
        /// </summary>
        public ExampleData[] Rows => rows;

        /// <summary>
        /// 行データ配列を指定して初期化します。
        /// </summary>
        /// <param name="rows">行データ配列です。</param>
        public ExampleDataList(ExampleData[] rows)
        {
            this.rows = rows;
        }

        /// <summary>
        /// JSON文字列から復元します。
        /// </summary>
        /// <param name="json">JSON文字列です。</param>
        /// <returns>復元した<see cref="ExampleDataList"/>を返却します。</returns>
        public static ExampleDataList FromJson(string json)
        {
            return JsonUtility.FromJson<ExampleDataList>(json);
        }

        /// <summary>
        /// JSON文字列に変換します。
        /// </summary>
        /// <returns>JSON文字列を返却します。</returns>
        public string ToJson()
        {
            return JsonUtility.ToJson(this);
        }
    }
}
