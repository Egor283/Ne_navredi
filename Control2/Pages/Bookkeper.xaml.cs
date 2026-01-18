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
using static Control2.Classes.Utils;

namespace Control2.Pages
{
    /// <summary>
    /// Логика взаимодействия для Bookkeper.xaml
    /// </summary>
    public partial class Bookkeper : Page
    {
        public Bookkeper()
        {
            InitializeComponent();
            FioLb.Content = fio;
        }

        private void OtBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Report());
        }
    }
}
