using System;

namespace Ratoburn.Shared
{
    public sealed class Stacker
    {
        public int Id { get; set; }
        public string State { get; set; }
        public int Rate { get; set; }
        public int Quantity { get; set; }
        public double Lift { get; set; }
    }

    public static class StackerDemo
    {
        public static Stacker[] Get(DateTime now)
        {
            long tick = now.Ticks / TimeSpan.TicksPerSecond;
            int phase = (int)(tick / 12 % 4);
            var result = new Stacker[4];
            for (int i = 0; i < 4; i++)
            {
                int state = (i + phase) % 4;
                result[i] = new Stacker
                {
                    Id = i + 1,
                    State = new[] { "가동", "가동", "대기", "이상" }[state],
                    Rate = state < 2 ? 92 + i : 0,
                    Quantity = 120 + i * 35,
                    Lift = state < 2 ? (1 + Math.Sin(tick * 0.8 + i)) / 2 : 0
                };
            }
            return result;
        }
    }
}
