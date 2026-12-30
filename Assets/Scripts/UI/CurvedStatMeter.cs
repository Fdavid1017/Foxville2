using UnityEngine;
using UnityEngine.UIElements;

namespace UI
{
    [UxmlElement]
    public partial class CurvedStatMeter : VisualElement
    {
        [UxmlAttribute]
        public Color FillColor { get; set; } = new Color32(239, 116, 95, 255);

        readonly VisualElement fill;

        public CurvedStatMeter()
        {
            fill = new VisualElement { name = "Fill", pickingMode = PickingMode.Ignore };
            fill.AddToClassList("stat-fill");
            Add(fill);
            fill.RegisterCallback<GeometryChangedEvent>(_ => MarkDirtyRepaint());
            generateVisualContent += Draw;
        }

        void Draw(MeshGenerationContext context)
        {
            var rect = contentRect;
            if (rect.width <= 44 || rect.height <= 0) return;

            var start = new Vector2(22, rect.height * 0.73f);
            var end = new Vector2(rect.width - 22, start.y);
            var leftControl = new Vector2(rect.width * 0.3f, rect.height * 0.24f);
            var rightControl = new Vector2(rect.width * 0.7f, leftControl.y);
            var painter = context.painter2D;
            painter.lineCap = LineCap.Round;

            Stroke(painter, start, leftControl, rightControl, end, new Color32(210, 150, 110, 255), 35);
            Stroke(painter, start + Vector2.up, leftControl + Vector2.up, rightControl + Vector2.up,
                end + Vector2.up, new Color32(238, 191, 153, 255), 29);

            var progress = Mathf.Clamp01(fill.layout.width / rect.width);
            if (!(progress > 0)) return;

            var first = Vector2.Lerp(start, leftControl, progress);
            var middle = Vector2.Lerp(leftControl, rightControl, progress);
            var last = Vector2.Lerp(rightControl, end, progress);
            var second = Vector2.Lerp(first, middle, progress);
            var tip = Vector2.Lerp(second, Vector2.Lerp(middle, last, progress), progress);

            var edge = Color.Lerp(FillColor, new Color32(146, 55, 24, 255), 0.28f);
            Stroke(painter, start, first, second, tip, edge, 32);
            Stroke(painter, start, first, second, tip, FillColor, 27);
            var shine = Vector2.down * 7;
            Stroke(painter, start + shine, first + shine, second + shine, tip + shine,
                Color.Lerp(FillColor, Color.white, 0.22f), 5);
        }

        static void Stroke(Painter2D painter, Vector2 start, Vector2 leftControl, Vector2 rightControl,
            Vector2 end, Color color, float width)
        {
            painter.strokeColor = color;
            painter.lineWidth = width;
            painter.BeginPath();
            painter.MoveTo(start);
            painter.BezierCurveTo(leftControl, rightControl, end);
            painter.Stroke();
        }
    }
}
