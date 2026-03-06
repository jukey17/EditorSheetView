using System;
using Jukey17Games.Utilities.EditorSheetView.Runtime;
using UnityEngine;

namespace EditorSheetViewExamples.Runtime
{
    /// <summary>
    /// サンプル用の列挙値です。
    /// </summary>
    public enum ComposedDataEnum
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
    /// サンプル用のフラグ列挙値です。
    /// </summary>
    [Flags]
    public enum ComposedDataEnumFlags
    {
        /// <summary>
        /// 何も選択していない値です。
        /// </summary>
        None = 0,
        /// <summary>
        /// 1つ目の値です。
        /// </summary>
        Foo = 1,
        /// <summary>
        /// 2つ目の値です。
        /// </summary>
        Bar = 2,
        /// <summary>
        /// 3つ目の値です。
        /// </summary>
        Baz = 4,
    }

    /// <summary>
    /// サンプル用の行データを表すクラスです。
    /// </summary>
    [Serializable]
    public sealed class ComposedData
    {
        [SerializeField, SheetColumnTarget, SheetColumnOrder(0), SheetColumnWidth(60.0f, false), SheetReadOnly]
        private int id;
        [SerializeField, SheetColumnTarget, SheetColumnOrder(1), SheetColumnWidth(180.0f)]
        private string key;
        [SerializeField, SheetColumnTarget] private bool checkValue;
        [SerializeField, SheetColumnTarget] private ComposedDataEnum enumValue;
        [SerializeField, SheetColumnTarget] private ComposedDataEnumFlags enumFlagsValue;
        [SerializeField, SheetColumnTarget] private int intValue;
        [SerializeField, SheetColumnTarget, SheetIntSliderParams(0, 10)] private int intSliderValue;
        [SerializeField, SheetColumnTarget] private long longValue;
        [SerializeField, SheetColumnTarget] private float floatValue;
        [SerializeField, SheetColumnTarget, SheetFloatSliderParams(0.0f, 1.0f)] private float floatSliderValue;
        [SerializeField, SheetColumnTarget] private double doubleValue;
        [SerializeField, SheetColumnTarget] private Vector2 vector2Value;
        [SerializeField, SheetColumnTarget] private Vector3 vector3Value;
        [SerializeField, SheetColumnTarget] private Vector4 vector4Value;
        [SerializeField, SheetColumnTarget] private Vector2Int vector2IntValue;
        [SerializeField, SheetColumnTarget] private Vector3Int vector3IntValue;
        [SerializeField, SheetColumnTarget] private Rect rectValue;
        [SerializeField, SheetColumnTarget] private RectInt rectIntValue;
        [SerializeField, SheetColumnTarget] private Bounds boundsValue;
        [SerializeField, SheetColumnTarget] private BoundsInt boundsIntValue;
        [SerializeField, SheetColumnTarget] private Color colorValue;
        [SerializeField, SheetColumnTarget] private Gradient gradientValue;
        [SerializeField, SheetColumnTarget] private AnimationCurve curveValue;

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
        public ComposedDataEnum EnumValue => enumValue;

        /// <summary>
        /// フラグ列挙値を取得します。
        /// </summary>
        public ComposedDataEnumFlags EnumFlagsValue => enumFlagsValue;

        /// <summary>
        /// int値を取得します。
        /// </summary>
        public int IntValue => intValue;

        /// <summary>
        /// intスライダー値を取得します。
        /// </summary>
        public int IntSliderValue => intSliderValue;

        /// <summary>
        /// long値を取得します。
        /// </summary>
        public long LongValue => longValue;

        /// <summary>
        /// float値を取得します。
        /// </summary>
        public float FloatValue => floatValue;

        /// <summary>
        /// floatスライダー値を取得します。
        /// </summary>
        public float FloatSliderValue => floatSliderValue;

        /// <summary>
        /// double値を取得します。
        /// </summary>
        public double DoubleValue => doubleValue;

        /// <summary>
        /// Vector2値を取得します。
        /// </summary>
        public Vector2 Vector2Value => vector2Value;

        /// <summary>
        /// Vector3値を取得します。
        /// </summary>
        public Vector3 Vector3Value => vector3Value;

        /// <summary>
        /// Vector4値を取得します。
        /// </summary>
        public Vector4 Vector4Value => vector4Value;

        /// <summary>
        /// Vector2Int値を取得します。
        /// </summary>
        public Vector2Int Vector2IntValue => vector2IntValue;

        /// <summary>
        /// Vector3Int値を取得します。
        /// </summary>
        public Vector3Int Vector3IntValue => vector3IntValue;

        /// <summary>
        /// Rect値を取得します。
        /// </summary>
        public Rect RectValue => rectValue;

        /// <summary>
        /// RectInt値を取得します。
        /// </summary>
        public RectInt RectIntValue => rectIntValue;

        /// <summary>
        /// Bounds値を取得します。
        /// </summary>
        public Bounds BoundsValue => boundsValue;

        /// <summary>
        /// BoundsInt値を取得します。
        /// </summary>
        public BoundsInt BoundsIntValue => boundsIntValue;

        /// <summary>
        /// Color値を取得します。
        /// </summary>
        public Color ColorValue => colorValue;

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
        /// <param name="enumFlagsValue">フラグ列挙値です。</param>
        /// <param name="intValue">int値です。</param>
        /// <param name="intSliderValue">intスライダー値です。</param>
        /// <param name="longValue">long値です。</param>
        /// <param name="floatValue">float値です。</param>
        /// <param name="floatSliderValue">floatスライダー値です。</param>
        /// <param name="doubleValue">double値です。</param>
        /// <param name="vector2Value">Vector2値です。</param>
        /// <param name="vector3Value">Vector3値です。</param>
        /// <param name="vector4Value">Vector4値です。</param>
        /// <param name="vector2IntValue">Vector2Int値です。</param>
        /// <param name="vector3IntValue">Vector3Int値です。</param>
        /// <param name="rectValue">Rect値です。</param>
        /// <param name="rectIntValue">RectInt値です。</param>
        /// <param name="boundsValue">Bounds値です。</param>
        /// <param name="boundsIntValue">BoundsInt値です。</param>
        /// <param name="colorValue">Color値です。</param>
        /// <param name="gradientValue">グラデーション値です。</param>
        /// <param name="curveValue">カーブ値です。</param>
        public ComposedData(
            int id,
            string key,
            bool checkValue,
            ComposedDataEnum enumValue,
            ComposedDataEnumFlags enumFlagsValue,
            int intValue,
            int intSliderValue,
            long longValue,
            float floatValue,
            float floatSliderValue,
            double doubleValue,
            Vector2 vector2Value,
            Vector3 vector3Value,
            Vector4 vector4Value,
            Vector2Int vector2IntValue,
            Vector3Int vector3IntValue,
            Rect rectValue,
            RectInt rectIntValue,
            Bounds boundsValue,
            BoundsInt boundsIntValue,
            Color colorValue,
            Gradient gradientValue,
            AnimationCurve curveValue)
        {
            this.id = id;
            this.key = key;
            this.checkValue = checkValue;
            this.enumValue = enumValue;
            this.enumFlagsValue = enumFlagsValue;
            this.intValue = intValue;
            this.intSliderValue = intSliderValue;
            this.longValue = longValue;
            this.floatValue = floatValue;
            this.floatSliderValue = floatSliderValue;
            this.doubleValue = doubleValue;
            this.vector2Value = vector2Value;
            this.vector3Value = vector3Value;
            this.vector4Value = vector4Value;
            this.vector2IntValue = vector2IntValue;
            this.vector3IntValue = vector3IntValue;
            this.rectValue = rectValue;
            this.rectIntValue = rectIntValue;
            this.boundsValue = boundsValue;
            this.boundsIntValue = boundsIntValue;
            this.colorValue = colorValue;
            this.gradientValue = gradientValue;
            this.curveValue = curveValue;
        }
    }

    /// <summary>
    /// <see cref="ComposedData"/> の一覧を扱うラッパーです。
    /// </summary>
    [Serializable]
    public sealed class ComposedDataList
    {
        [SerializeField] private ComposedData[] rows;

        /// <summary>
        /// 行データ配列を取得します。
        /// </summary>
        public ComposedData[] Rows => rows;

        /// <summary>
        /// 行データ配列を指定して初期化します。
        /// </summary>
        /// <param name="rows">行データ配列です。</param>
        public ComposedDataList(ComposedData[] rows)
        {
            this.rows = rows;
        }

        /// <summary>
        /// JSON文字列から復元します。
        /// </summary>
        /// <param name="json">JSON文字列です。</param>
        /// <returns>復元した<see cref="ComposedDataList"/>を返却します。</returns>
        public static ComposedDataList FromJson(string json)
        {
            return JsonUtility.FromJson<ComposedDataList>(json);
        }

        /// <summary>
        /// JSON文字列に変換します。
        /// </summary>
        /// <returns>JSON文字列を返却します。</returns>
        public string ToJson()
        {
            return JsonUtility.ToJson(this, true);
        }
    }
}
