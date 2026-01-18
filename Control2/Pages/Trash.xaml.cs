using Control2.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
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
    /// Логика взаимодействия для Trash.xaml
    /// </summary>
    public partial class Trash : Page
    {
        private float score;
        public Trash()
        {
            InitializeComponent();
            ClientCb.ItemsSource = BD.Client.ToList();
            ServiceCb.ItemsSource = BD.Service.ToList();
            MainGrid.DataContext = new Order() { dateStart = DateTime.Now, OrderService = new ObservableCollection<OrderService>(), statusId = 1};
        }

        private void NewClientBtn_Click(object sender, RoutedEventArgs e)
        {
            WinAddClient wnd = new WinAddClient();
            wnd.ShowDialog();
            BD.Client.Load();
            ClientCb.ItemsSource = BD.Client.ToList();
        }

        private void CodeTb_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) 
            {
                MainSp.Visibility = Visibility.Visible;
            }
        }

        private void AddserviceBtn_Click(object sender, RoutedEventArgs e)
        {
            var order = MainGrid.DataContext as Order;
            var service = ServiceCb.SelectedItem as Service;
            if (service != null)
            {
                order.OrderService.Add(new OrderService() { Service = service, statusServiceId = 1});
                score += float.Parse(service.price);
                ScoreLb.Text = score.ToString();
            }
        }

        private void SoxBtn_Click(object sender, RoutedEventArgs e)
        {
            BD.Order.Add(MainGrid.DataContext as Order);
            BD.SaveChanges();
            NavigationService.GoBack();
        }
    }
}
