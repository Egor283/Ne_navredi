using Control2.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Control2
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void MainFrame_LoadCompleted(object sender, NavigationEventArgs e)
        {
            TitleLb.Content = (e.Content as Page).Title;
        }

        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new Auth();
        }
    }
}
