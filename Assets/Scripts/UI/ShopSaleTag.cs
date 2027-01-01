using UnityEngine;
using UnityEngine.UIElements;

namespace MainGame
{
    internal sealed class ShopSaleTag : VisualElement
    {
        readonly Label discount = new();
        readonly Label original = new();
        readonly bool showQuantity;
        int percent, remaining;

        public ShopSaleTag(bool showQuantity = false)
        {
            this.showQuantity = showQuantity;
            if (showQuantity) generateVisualContent += DrawPriceTag;
            else generateVisualContent += DrawStitches;
            pickingMode = PickingMode.Ignore;
            AddToClassList("sale-tag");
            Add(discount);
            Add(original);
            original.AddToClassList("sale-original");
            var strike = new VisualElement();
            strike.AddToClassList("sale-strike");
            original.Add(strike);
            style.display = DisplayStyle.None;
        }

        void DrawPriceTag(MeshGenerationContext context)
        {
            var pen = context.painter2D;
            float tip = layout.width - 6;
            float mid = layout.height / 2;
            pen.lineJoin = LineJoin.Round;
            pen.lineCap = LineCap.Round;
            pen.BeginPath();
            pen.MoveTo(new Vector2(9, 2));
            pen.LineTo(new Vector2(tip - 18, 2));
            pen.LineTo(new Vector2(tip, mid - 5));
            pen.LineTo(new Vector2(tip, mid + 5));
            pen.LineTo(new Vector2(tip - 18, layout.height - 2));
            pen.LineTo(new Vector2(9, layout.height - 2));
            pen.ArcTo(new Vector2(2, layout.height - 2), new Vector2(2, mid), 7);
            pen.ArcTo(new Vector2(2, 2), new Vector2(9, 2), 7);
            pen.ClosePath();
            pen.fillColor = new Color32(231, 32, 49, 255);
            pen.Fill();
            pen.strokeColor = new Color32(190, 26, 43, 255);
            pen.lineWidth = 2;
            pen.Stroke();

            pen.BeginPath();
            pen.MoveTo(new Vector2(10, 4));
            pen.LineTo(new Vector2(tip - 19, 4));
            pen.strokeColor = new Color32(255, 104, 100, 255);
            pen.Stroke();

            var eyelet = new Vector2(tip - 10, mid);
            pen.BeginPath();
            pen.Arc(eyelet, 4, Angle.Degrees(0), Angle.Degrees(360));
            pen.fillColor = Color.white;
            pen.Fill();
            pen.BeginPath();
            pen.MoveTo(eyelet);
            pen.BezierCurveTo(new Vector2(tip - 7, mid - 13), new Vector2(tip + 9, 0), new Vector2(tip + 4, mid - 3));
            pen.strokeColor = new Color32(61, 58, 65, 255);
            pen.lineWidth = 2.5f;
            pen.Stroke();
        }

        void DrawStitches(MeshGenerationContext context)
        {
            var painter = context.painter2D;
            painter.strokeColor = new Color(1f, .84f, .75f);
            painter.lineWidth = 1.5f;
            painter.BeginPath();
            for (float x = 7; x < layout.width - 10; x += 8)
            {
                painter.MoveTo(new Vector2(x, 5));
                painter.LineTo(new Vector2(x + 4, 5));
                painter.MoveTo(new Vector2(x, layout.height - 7));
                painter.LineTo(new Vector2(x + 4, layout.height - 7));
            }
            painter.Stroke();
        }

        public void Show(DailyOffers.Offer offer, int price)
        {
            style.display = offer == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (offer == null) return;
            original.text = price.ToString();
            if (percent == offer.Percent && remaining == offer.Remaining) return;
            percent = offer.Percent;
            remaining = offer.Remaining;
            discount.text = showQuantity
                ? LocalizationHelper.GetLocalizedString("Main", "Shop.DiscountRemaining", offer.Percent, offer.Remaining)
                : LocalizationHelper.GetLocalizedString("Main", "Shop.Discount", offer.Percent);
        }
    }
}
