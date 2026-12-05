using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using Ratoburn.Shared;

namespace Ratoburn.MES
{
    public sealed class StackerPanel : FrameworkElement
    {
        private readonly DispatcherTimer timer = new DispatcherTimer();
        public StackerPanel()
        {
            Height = 290;
            timer.Interval = TimeSpan.FromMilliseconds(500);
            timer.Tick += (s, e) => InvalidateVisual();
            Loaded += (s, e) => { if (IsVisible) timer.Start(); };
            Unloaded += (s, e) => timer.Stop();
            IsVisibleChanged += (s, e) =>
            {
                if (IsLoaded && IsVisible) timer.Start();
                else timer.Stop();
            };
        }

        private static Brush B(string hex) => new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        private static void Text(DrawingContext dc, string text, double x, double y, double size, Brush brush)
        {
            dc.DrawText(new FormattedText(text, System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight, new Typeface("Malgun Gothic"), size, brush, 1), new Point(x, y));
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            if (ActualWidth <= 0) return;
            dc.PushTransform(new ScaleTransform(ActualWidth / 800, 1));
            dc.DrawRoundedRectangle(B("#142B46"), null, new Rect(0, 0, 800, 280), 8, 8);
            var units = StackerDemo.Get(DateTime.Now);
            Text(dc, "공정현황 | 제품 적재용 스태커 4대 | DEMO", 16, 10, 17, Brushes.White);
            Text(dc, "가동 " + units.Count(x => x.State == "가동") + "대   대기 1대   이상 1대", 16, 36, 13, Brushes.LightGray);
            foreach (var m in units)
            {
                double x = 16 + ((m.Id - 1) % 2) * 390;
                double y = 60 + ((m.Id - 1) / 2) * 106;
                Brush state = B(m.State == "가동" ? "#38D996" : m.State == "대기" ? "#F5C451" : "#FF7272");
                dc.DrawRoundedRectangle(B("#203B57"), new Pen(state, 1), new Rect(x, y, 378, 98), 5, 5);
                dc.DrawRectangle(B("#758EA5"), null, new Rect(x + 15, y + 75, 130, 9));
                dc.DrawRectangle(B("#B9C9D6"), null, new Rect(x + 23, y + 15, 7, 60));
                dc.DrawRectangle(B("#B9C9D6"), null, new Rect(x + 110, y + 15, 7, 60));
                dc.DrawRectangle(B("#B9C9D6"), null, new Rect(x + 23, y + 15, 94, 7));
                double lift = y + 64 - m.Lift * 30;
                dc.DrawRectangle(B("#D4A66A"), null, new Rect(x + 38, lift - 15, 64, 15));
                dc.DrawRectangle(B("#E9C48B"), null, new Rect(x + 33, lift, 74, 5));
                dc.DrawEllipse(state, null, new Point(x + 133, y + 23), 5, 5);
                Text(dc, "STACKER 0" + m.Id, x + 155, y + 10, 15, Brushes.White);
                Text(dc, m.State + " | 가동률(가상) " + m.Rate + "%", x + 155, y + 34, 13, state);
                Text(dc, "적재 수량(가상) " + m.Quantity + " EA", x + 155, y + 58, 13, Brushes.White);
            }
            dc.Pop();
        }
    }
}
