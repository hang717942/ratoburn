using Microsoft.Maui.Graphics;
using Ratoburn.Shared;

namespace Ratoburn.Mobile;

public sealed class StackerDrawing : IDrawable
{
    public void Draw(ICanvas c, RectF rect)
    {
        c.FillColor = Color.FromArgb("#142B46");
        c.FillRoundedRectangle(rect, 8);
        var units = StackerDemo.Get(DateTime.Now);
        c.FontColor = Colors.White;
        c.FontSize = 13;
        c.DrawString("스태커 4대 | 가동 2 · 대기 1 · 이상 1", 8, 5, rect.Width-16, 30, HorizontalAlignment.Center, VerticalAlignment.Center);
        float w = (rect.Width-24)/2;
        foreach (var m in units)
        {
            float x = 8 + ((m.Id-1)%2)*(w+8);
            float y = 40 + ((m.Id-1)/2)*148;
            var state = Color.FromArgb(m.State=="가동" ? "#38D996" : m.State=="대기" ? "#F5C451" : "#FF7272");
            c.FillColor = Color.FromArgb("#203B57");
            c.FillRoundedRectangle(x,y,w,140,5);
            c.StrokeColor = state;
            c.StrokeSize = 1;
            c.DrawRoundedRectangle(x,y,w,140,5);
            c.FontColor = Colors.White;
            c.FontSize = 12;
            c.DrawString($"STACKER 0{m.Id}",x,y+5,w,18,HorizontalAlignment.Center,VerticalAlignment.Center);
            float left=x+w*.2f, right=x+w*.8f;
            c.FillColor=Color.FromArgb("#B9C9D6");
            c.FillRectangle(left,y+29,5,58);
            c.FillRectangle(right-5,y+29,5,58);
            c.FillRectangle(left,y+29,right-left,5);
            c.FillColor=Color.FromArgb("#758EA5");
            c.FillRectangle(left-5,y+87,right-left+10,6);
            float lift=y+80-(float)m.Lift*30;
            c.FillColor=Color.FromArgb("#D4A66A");
            c.FillRectangle(left+10,lift-13,right-left-20,13);
            c.FillColor=Color.FromArgb("#E9C48B");
            c.FillRectangle(left+7,lift,right-left-14,5);
            c.FillColor=state;
            c.FillCircle(right+5,y+28,4);
            c.FontColor=state;
            c.DrawString($"{m.State} | {m.Rate}%",x,y+98,w,17,HorizontalAlignment.Center,VerticalAlignment.Center);
            c.FontColor=Colors.White;
            c.DrawString($"적재 {m.Quantity} EA",x,y+117,w,17,HorizontalAlignment.Center,VerticalAlignment.Center);
        }
    }
}
