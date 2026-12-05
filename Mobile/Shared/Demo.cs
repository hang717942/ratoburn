namespace Ratoburn.Shared;

public record Production(string Date, string Lot, string Machine, double Weight, double Defect, double Hours);
public record Tag(string Machine, string Name, double PV, double SV, string Unit, bool Alarm);
public record Snapshot(string Mode, Production[] Production, Tag[] Tags, double Target, double PlannedHours);

public static class Demo
{
    public static Snapshot Get()
    {
        var date = DateTime.Today.ToString("yyyy-MM-dd");
        var rows = new Production[]
        {
            new(date, "DEMO-001", "압출 1호기", 1480, 24, 8),
            new(date, "DEMO-002", "압출 2호기", 1520, 25, 8)
        };
        var tags = new List<Tag>();
        for (int i = 1; i <= 4; i++)
        {
            foreach (var t in new[] { ("실린더 온도",185d,5d,"℃"), ("다이스 온도",190d,5d,"℃"), ("프로파일 온도",165d,5d,"℃"), ("압출속도",2.5d,.2d,"m/min") })
            {
                double pv = Math.Round(t.Item2 + (Random.Shared.NextDouble()*2-1)*t.Item3*1.5, 2);
                tags.Add(new($"압출 {i}호기", t.Item1, pv, t.Item2, t.Item4, Math.Abs(pv-t.Item2)>t.Item3));
            }
        }
        return new("DEMO", rows, tags.ToArray(), 3200, 16);
    }
}
