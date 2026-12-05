using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using System.Net.Http.Json;
using Ratoburn.Shared;

namespace Ratoburn.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp() => MauiApp.CreateBuilder().UseMauiApp<App>().Build();
}
public class App : Application
{
    protected override Window CreateWindow(IActivationState? state) => new(new MainPage());
}
public class MainPage : ContentPage
{
    readonly VerticalStackLayout body = new() { Spacing=12, Padding=16 };
    readonly Label status = new() { TextColor=Colors.White };
    readonly Entry url = new() { Placeholder="https://서버주소/", Text=Preferences.Default.Get("api","") };
    readonly Switch remote = new();
    readonly DatePicker date = new() { Date=DateTime.Today };
    readonly Picker machine = new() { Title="설비 선택" };
    readonly HttpClient http = new() { Timeout=TimeSpan.FromSeconds(10) };
    readonly GraphicsView factory = new() { Drawable=new StackerDrawing(), HeightRequest=344 };
    readonly Microsoft.Maui.Dispatching.IDispatcherTimer timer;
    Snapshot data = Demo.Get();
    string tab="대시보드";
    bool busy;
    static Label L(string s,int size=15) => new() { Text=s, FontSize=size, TextColor=Color.FromArgb("#16324A") };
    static Button B(string s,Action a)
    {
        var b=new Button { Text=s, BackgroundColor=Color.FromArgb("#245A81"), TextColor=Colors.White };
        b.Clicked+=(o,e)=>a();
        return b;
    }
    public MainPage()
    {
        BackgroundColor=Color.FromArgb("#EDF3F8");
        var root=new Grid { RowDefinitions={new(GridLength.Auto),new(GridLength.Auto),new(GridLength.Star)} };
        var header=new VerticalStackLayout { BackgroundColor=Color.FromArgb("#16324A"),Padding=16,
            Children={new Label { Text="RATOBURN MES",FontSize=24,TextColor=Colors.White,FontAttributes=FontAttributes.Bold },status} };
        root.Add(header);
        var nav=new HorizontalStackLayout { Spacing=5,Padding=8 };
        foreach(var t in new[]{"대시보드","생산실적","공정","경보","설정"})
            nav.Children.Add(B(t,()=>{tab=t;Render();}));
        root.Add(new ScrollView { Orientation=ScrollOrientation.Horizontal,Content=nav },0,1);
        root.Add(new ScrollView { Content=body },0,2);
        Content=root;
        machine.ItemsSource=new[]{"전체","압출 1호기","압출 2호기","압출 3호기","압출 4호기"};
        machine.SelectedIndex=0;
        machine.SelectedIndexChanged+=(s,e)=>{if(tab=="생산실적")Render();};
        date.DateSelected+=(s,e)=>{if(tab=="생산실적")Render();};
        timer=Dispatcher.CreateTimer();
        timer.Interval=TimeSpan.FromMilliseconds(500);
        timer.Tick+=(s,e)=>{if(tab=="대시보드"||tab=="공정")factory.Invalidate();};
        Render();
    }
    protected override void OnAppearing(){base.OnAppearing();timer.Start();}
    protected override void OnDisappearing(){timer.Stop();base.OnDisappearing();}
    void Card(string title,string value,string detail="")
    {
        body.Children.Add(new Border { BackgroundColor=Colors.White,Stroke=Color.FromArgb("#D5E2EC"),Padding=14,
            Content=new VerticalStackLayout { Spacing=5,Children={L(title),L(value,24),L(detail,13)} } });
    }
    void Factory()
    {
        body.Children.Add(L("공정현황 · 제품 적재용 스태커",18));
        body.Children.Add(L("DEMO | 가상 상태·가동률·적재수량(EA)",12));
        body.Children.Add(factory);
        factory.Invalidate();
    }
    void Render()
    {
        body.Children.Clear();
        status.Text=$"{data.Mode} | 가상 데이터 | {DateTime.Now:HH:mm:ss}";
        body.Children.Add(L(tab,24));
        body.Children.Add(B("새로고침",()=>_=Refresh()));
        var rows=data.Production.Where(x=>x.Date==DateTime.Today.ToString("yyyy-MM-dd")).ToArray();
        double w=rows.Sum(x=>x.Weight),d=rows.Sum(x=>x.Defect),h=rows.Sum(x=>x.Hours);
        string Ratio(double a,double b)=>b>0?$"{a/b*100:F1}%":"—";
        switch(tab)
        {
            case "대시보드":
                Factory();
                Card("금일 생산량",$"{w:N0} kg",$"가상 목표 {data.Target:N0} kg");
                Card("목표 달성률",Ratio(w,data.Target));
                Card("공정 불량률",Ratio(d,w),$"불량 {d:N0} kg");
                Card("시간당 생산량",h>0?$"{w/h:F1} kg/h":"—","구축 전 예시 165.7 / 목표 예시 182.3 kg/h");
                Card("설비 가동률",Ratio(h,data.PlannedHours),"가상 계획시간 대비 설비 가동시간");
                Card("현재 경보",$"{data.Tags.Count(x=>x.Alarm)} 건");
                break;
            case "생산실적":
                body.Children.Add(date);
                body.Children.Add(machine);
                var filtered=data.Production.Where(x=>x.Date==(date.Date is DateTime selectedDate ? selectedDate.ToString("yyyy-MM-dd") : "") &&
                    (machine.SelectedIndex<=0||x.Machine==machine.SelectedItem?.ToString())).ToArray();
                Card("조회 합계",$"{filtered.Sum(x=>x.Weight):N0} kg");
                if(filtered.Length==0)body.Children.Add(L("조회 데이터 없음"));
                foreach(var x in filtered)Card(x.Machine,$"{x.Weight:N0} kg",$"{x.Date} | {x.Lot}\n불량 {x.Defect} kg / 가동 {x.Hours} h");
                break;
            case "공정":
            case "경보":
                if(tab=="공정")Factory();
                foreach(var t in data.Tags.Where(t=>tab=="공정"||t.Alarm))
                    Card(t.Machine+" / "+t.Name,$"{t.PV} {t.Unit}",$"SV {t.SV} | {(t.Alarm?"경보":"정상")}");
                break;
            case "설정":
                body.Children.Add(L("원격 DEMO API 사용"));
                body.Children.Add(remote);
                body.Children.Add(url);
                body.Children.Add(L("HTTPS만 허용. 운영 DB 미연동."));
                body.Children.Add(B("저장 및 연결",()=>_=Refresh()));
                break;
        }
    }
    async Task Refresh()
    {
        if(busy)return;
        busy=true;
        try
        {
            if(remote.IsToggled)
            {
                if(!Uri.TryCreate(url.Text,UriKind.Absolute,out var uri)||uri.Scheme!="https")
                    throw new Exception("HTTPS 서버 주소를 입력하세요.");
                var endpoint=new Uri(uri.ToString().TrimEnd('/')+"/api/snapshot");
                data=await http.GetFromJsonAsync<Snapshot>(endpoint)??throw new Exception("응답 없음");
                Preferences.Default.Set("api",url.Text??"");
            }
            else data=Demo.Get();
            Render();
        }
        catch(Exception e){status.Text="조회 실패 | 기존 데이터 유지: "+e.Message;}
        finally{busy=false;}
    }
}
