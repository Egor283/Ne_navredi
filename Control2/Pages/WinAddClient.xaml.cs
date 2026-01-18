using Control2.Data;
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
using System.Windows.Shapes;
using static Control2.Classes.Utils;

namespace Control2.Pages
{
    /// <summary>
    /// Логика взаимодействия для WinAddClient.xaml
    /// </summary>
    public partial class WinAddClient : Window
    {
        public WinAddClient()
        {
            InitializeComponent();
            grid1.DataContext = new Client();
            organizationIdComboBox.ItemsSource = BD.Organization.ToList();
        }

        private void SoxBtn_Click(object sender, RoutedEventArgs e)
        {
            BD.Client.Add(grid1.DataContext as Client);
            BD.SaveChanges();
            Close();
        }
    }
}
