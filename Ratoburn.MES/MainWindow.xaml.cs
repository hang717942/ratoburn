using System.Windows;
namespace Ratoburn.MES
{
    public partial class MainWindow : Window
    {
        readonly MainViewModel vm = new MainViewModel();
        public MainWindow()
        {
            InitializeComponent();
            DataContext=vm;
            Closed += (s,e)=>vm.Dispose();
        }
        void MenuChanged(object s,RoutedPropertyChangedEventArgs<object> e)
        {
            var m=e.NewValue as Menu;
            if(m!=null && m.Children.Count==0) vm.Navigate(m.Name);
        }
    }
}
