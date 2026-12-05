using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Linq;
using System.Windows.Input;
using System.Windows.Threading;
using System.Data;
using System.Threading.Tasks;
namespace Ratoburn.MES
{
    public class Menu
    {
        public string Name
        {
            get;
            set;
        }
        public List<Menu> Children
        {
            get;
            set;
        }
        =new List<Menu>();
    }
    public class Cmd:ICommand
    {
        readonly Action a;
        readonly Func<bool> can;
        public Cmd(Action a,Func<bool> can=null)
        {
            this.a=a;
            this.can=can;
        }
        public bool CanExecute(object p)=>can==null||can();
        public void Execute(object p)=>a();
        public event EventHandler CanExecuteChanged
        {
            add
            {
                CommandManager.RequerySuggested+=value;
            }
            remove
            {
                CommandManager.RequerySuggested-=value;
            }
        }
    }
    public class MainViewModel:INotifyPropertyChanged,IDisposable
    {
        public event PropertyChangedEventHandler PropertyChanged;
        void Notify([CallerMemberName]string n=null)=>PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(n));
        public List<Menu> Menus
        {
            get;
        }
        =new List<Menu>();
        public string Search
        {
            get;
            set;
        }
        ="";
        public object Selected
        {
            get;
            set;
        }
        bool useDatabase;
        bool loadedDatabase;
        public bool UseDatabase
        {
            get=>useDatabase;
            set
            {
                useDatabase=value;
                Notify();
            }
        }
        public System.Windows.Visibility FactoryVisibility => Title == "핵심성과지표" || Title == "공정모니터링" ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
        public bool ReadOnly=>Title!="제품정보";
        bool busy;
        string title="핵심성과지표",status="DEMO | 가상 데이터";
        public string Title
        {
            get=>title;
            set
            {
                title=value;
                Notify();
                Notify(nameof(ReadOnly));
                Notify(nameof(FactoryVisibility));
            }
        }
        public string Status
        {
            get=>status;
            set
            {
                status=value;
                Notify();
            }
        }
        DataView rows;
        public DataView Rows
        {
            get=>rows;
            set
            {
                rows=value;
                Notify();
            }
        }
        public ICommand RefreshCommand
        {
            get;
        }
        public ICommand NewCommand
        {
            get;
        }
        public ICommand SaveCommand
        {
            get;
        }
        public ICommand DisableCommand
        {
            get;
        }
        public ICommand ToggleCommand
        {
            get;
        }
        readonly DispatcherTimer timer=new DispatcherTimer();
        readonly Random rng=new Random();
        readonly DataTable products=ProductRepository.Table();
        readonly ProductRepository repo=new ProductRepository();
        public MainViewModel()
        {
            string[] groups=
            {
                "기준정보|거래처정보|제품정보|자재정보|제조조건|검사기준|BOM|설비점검항목","영업관리|주문등록|주문조회|납품지시|납품등록|납품조회|제품재고집계표","자재관리|자재발주|자재입고|자재재고집계표","생산관리|생산계획등록|작업지시|작업일보(배합)|작업일보(생산)|작업일보(설비점검)|작업일보(자가점검)|생산실적조회|경보 알람 발생 현황","품질관리|검사결과등록|검사성적서|품질분석","설비관리|설비등록|설비자재조회|설비보전관리|설비현황조회|SCADA","대시보드|핵심성과지표|공정모니터링|생산실적 조회","시스템관리|사용자정보|권한정보|사용로그정보"
            };
            foreach(var g in groups)
            {
                var a=g.Split('|');
                Menus.Add(new Menu
                {
                    Name=a[0],Children=a.Skip(1).Select(x=>new Menu
                    {
                        Name=x
                    }).ToList()
                });
            }
            products.Rows.Add("P001","PE 이중벽관","D300",25.5m,true);
            products.Rows.Add("P002","PE 이중벽관","D400",38.2m,true);
            RefreshCommand=new Cmd(()=>Run(Refresh),()=>!busy);
            NewCommand=new Cmd(()=>
            {
                var t=Rows.Table; t.Rows.Add("","","",0m,true);
            },()=>!busy&&Title=="제품정보"&&Rows!=null);
            SaveCommand=new Cmd(()=>Run(Save),()=>!busy&&Title=="제품정보");
            DisableCommand=new Cmd(()=>Run(Disable),()=>!busy&&Title=="제품정보"&&Selected is DataRowView);
            ToggleCommand=new Cmd(()=>
            {
                if(timer.IsEnabled)
                {
                    timer.Stop();Status="DEMO | SCADA 정지";
                }
                else
                {
                    Navigate("SCADA");timer.Start();Status="DEMO | SCADA 가상 데이터 가동";
                }
            },()=>!busy);
            timer.Interval=TimeSpan.FromSeconds(1);
            timer.Tick+=(s,e)=>Scada();
            Dashboard();
        }
        public void Navigate(string n)
        {
            if(busy)return;
            timer.Stop();
            Title=n;
            Run(Refresh);
        }
        async void Run(Func<Task> f)
        {
            if(busy)return;
            busy=true;
            CommandManager.InvalidateRequerySuggested();
            try
            {
                await f();
            }
            catch(Exception ex)
            {
                Status="오류: "+ex.Message;
            }
            finally
            {
                busy=false;
                CommandManager.InvalidateRequerySuggested();
            }
        }
        async Task Refresh()
        {
            Status="DEMO | 가상 데이터";
            switch(Title)
            {
                case "제품정보": loadedDatabase=UseDatabase;
                if(UseDatabase)
                {
                    Rows=(await repo.Load(Search)).DefaultView;
                    Status="MySQL | 제품정보 조회 완료";
                }
                else
                {
                    var v=products.DefaultView;
                    v.RowFilter="";
                    Rows=v;
                }
                break;
                case "SCADA":case "공정모니터링":Scada();
                break;
                case "핵심성과지표":Dashboard();
                break;
                case "생산실적조회":case "생산실적 조회":case "작업일보(생산)":Production();
                break;
                case "품질분석":Quality();
                break;
                default:Show(new[]
                {
                    "메뉴","상태"
                }
                ,new object[]
                {
                    Title,"화면 확장 예정 (미구현)"
                });
                break;
            }
        }
        async Task Save()
        {
            if(loadedDatabase!=UseDatabase)throw new Exception("모드 변경 후 조회를 먼저 실행하세요.");
            var t=Rows.Table;
            foreach(DataRow r in t.Rows)
            {
                if(string.IsNullOrWhiteSpace(Convert.ToString(r[0]))||string.IsNullOrWhiteSpace(Convert.ToString(r[1])))throw new Exception("제품코드 및 제품명 필수");
            }
            if(UseDatabase)
            {
                await repo.Save(t);
                await Refresh();
            }
            else Status="DEMO | 메모리 저장 완료 (종료 시 초기화)";
        }
        async Task Disable()
        {
            var r=Selected as DataRowView;
            if(r==null)return;
            r[4]=false;
            await Save();
        }
        void Show(string[] cols,params object[][] data)
        {
            var t=new DataTable();
            foreach(var c in cols)t.Columns.Add(c);
            foreach(var r in data)t.Rows.Add(r);
            Rows=t.DefaultView;
        }
        void Dashboard()
        {
            Show(new[]
            {
                "성과지표","구축 전(예시)","목표(예시)","현재(가상)"
            }
            ,new object[]
            {
                "시간당 생산량 (kg/h)",165.7,182.3,185.4
            }
            ,new object[]
            {
                "공정불량률 (%)",1.87,1.68,1.62
            }
            ,new object[]
            {
                "설비가동률 (%)","-","-",92.5
            });
        }
        void Production()
        {
            Show(new[]
            {
                "LOT","설비","생산중량 kg","불량중량 kg","가동시간 h"
            }
            ,new object[]
            {
                "DEMO-001","압출 1호기",1480,24,8
            }
            ,new object[]
            {
                "DEMO-002","압출 2호기",1520,25,8
            });
        }
        void Scada()
        {
            var data=new List<object[]>();
            for(int i=1;i<=4;i++)
            {
                foreach(var a in new[]
                {
                    Tuple.Create("실린더 온도",185.0,5.0,"℃"),Tuple.Create("다이스 온도",190.0,5.0,"℃"),Tuple.Create("프로파일 온도",165.0,5.0,"℃"),Tuple.Create("압출속도",2.5,0.2,"m/min")
                })
                {
                    double pv=a.Item2+(rng.NextDouble()*2-1)*a.Item3*1.5;
                    data.Add(new object[]
                    {
                        DateTime.Now.ToString("HH:mm:ss"),"압출 "+i+"호기",a.Item1,pv.ToString("F2"),a.Item2,a.Item4,Math.Abs(pv-a.Item2)>a.Item3?"경보":"정상"
                    });
                }
            }
            Show(new[]
            {
                "시각","설비","항목","PV","SV","단위","상태"
            }
            ,data.ToArray());
        }
        void Quality()
        {
            double[] x=
            {
                180,182,184,186,188
            }
            ,y=
            {
                12,13,12.5,14,15
            };
            double ax=x.Average(),ay=y.Average();
            double r=x.Zip(y,(a,b)=>(a-ax)*(b-ay)).Sum()/Math.Sqrt(x.Sum(a=>Math.Pow(a-ax,2))*y.Sum(b=>Math.Pow(b-ay,2)));
            Show(new[]
            {
                "공정변수","품질항목","표본수","Pearson r","비고"
            }
            ,new object[]
            {
                "압출온도","원강성",x.Length,r.ToString("F4"),"가상 데이터 / 단위 미확정"
            });
        }
        public void Dispose()=>timer.Stop();
    }
}
