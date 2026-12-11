using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace YW_Desktop_Widget
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CSVersionMoreDespBtnClick(object sender, RoutedEventArgs e)
        {
            var desp = new CSversionDesp();
            desp.Show();
            AboutNewVersion.Visibility = Visibility.Collapsed;
        }

        private void TitleMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        private void AddBIWCalendar1(object sender, RoutedEventArgs e)
        {
            var newBIWCalendar1 = new BIWCalendar1();
            newBIWCalendar1.Show();
        }
    }
}