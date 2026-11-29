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
    /// CSversionDesp.xaml 的交互逻辑
    /// </summary>
    public partial class CSversionDesp : Window
    {
        public CSversionDesp()
        {
            InitializeComponent();
        }

        private void TitleMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        private void ghpageset(object sender, Microsoft.Web.WebView2.Core.CoreWebView2InitializationCompletedEventArgs e)
        {
            ghpage.CoreWebView2.Settings.AreDevToolsEnabled = false;
            ghpage.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
        }
    }
}
