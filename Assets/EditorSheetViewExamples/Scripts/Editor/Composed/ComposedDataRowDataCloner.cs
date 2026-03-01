using EditorSheetViewExamples.Runtime;
using Jukey17Games.Utilities.EditorSheetView.Editor;
using UnityEngine;

namespace EditorSheetViewExamples.Editor
{
    /// <summary>
    /// <see cref="ComposedData"/> を行複製する実装です。
    /// </summary>
    public sealed class ComposedDataRowDataCloner : ISheetRowDataCloner<ComposedData>
    {
        /// <summary>
        /// 行データを複製します。
        /// </summary>
        /// <param name="source">複製元の行データです。</param>
        /// <returns>複製した行データを返却します。</returns>
        public ComposedData Clone(ComposedData source)
        {
            if (source == null)
            {
                return null;
            }

            // NOTE: 参照型の共有を避けるため個別に複製します。
            var gradient = CloneGradient(source.GradientValue);
            var curve = CloneCurve(source.CurveValue);

            return new ComposedData(
                source.ID,
                source.Key,
                source.CheckValue,
                source.EnumValue,
                source.EnumFlagsValue,
                source.IntValue,
                source.IntSliderValue,
                source.LongValue,
                source.FloatValue,
                source.FloatSliderValue,
                source.DoubleValue,
                source.Vector2Value,
                source.Vector3Value,
                source.Vector4Value,
                source.Vector2IntValue,
                source.Vector3IntValue,
                source.RectValue,
                source.RectIntValue,
                source.BoundsValue,
                source.BoundsIntValue,
                source.ColorValue,
                gradient,
                curve);
        }

        private static Gradient CloneGradient(Gradient source)
        {
            if (source == null)
            {
                return null;
            }

            var gradient = new Gradient
            {
                mode = source.mode
            };
            gradient.SetKeys(source.colorKeys, source.alphaKeys);
            return gradient;
        }

        private static AnimationCurve CloneCurve(AnimationCurve source)
        {
            if (source == null)
            {
                return null;
            }

            var curve = new AnimationCurve(source.keys)
            {
                preWrapMode = source.preWrapMode,
                postWrapMode = source.postWrapMode
            };
            return curve;
        }
    }
}

