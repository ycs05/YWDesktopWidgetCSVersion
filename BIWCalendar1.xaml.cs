using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace YW_Desktop_Widget
{
    /// <summary>
    /// BIWCalendar1.xaml 的交互逻辑
    /// </summary>
    public partial class BIWCalendar1 : Window
    {
        public BIWCalendar1()
        {
            InitializeComponent();
        }

        private void CalendarMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.DragMove();
            }    
        }
    }
}
