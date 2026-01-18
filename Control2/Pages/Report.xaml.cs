using Control2.Data;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// Логика взаимодействия для Report.xaml
    /// </summary>
    public partial class Report : Page
    {
        public Report()
        {
            InitializeComponent();
            ClientCb.ItemsSource = BD.Client.ToList();
            SDp.SelectedDate = DateTime.Now;
            PDp.SelectedDate = DateTime.Now;
        }

        private void Dg()
        {
            var client = ClientCb.SelectedItem as Client;
            if (client != null)
            {
                PhoneTb.Text = client.phone;
                var clientOrders = BD.Order.Where(el => el.clientId == client.id).ToList();
                List<OrderService> orders = new List<OrderService>();
                foreach (var order in clientOrders)
                {
                    if (order.dateStart.Date >= SDp.SelectedDate.Value.Date && order.dateStart.Date <= PDp.SelectedDate.Value.Date)
                    {
                        orders.AddRange(order.OrderService);
                    }
                }
                float score = 0;
                foreach (var order in orders)
                {
                    score += float.Parse(order.Service.price);
                }
                ServiceDg.ItemsSource = orders;
                ScoreLb.Text = score.ToString();
            }

        }

        private void ClientCb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Dg();
        }

        private void SDp_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            Dg();
        }

        private void PDp_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            Dg();
        }

        private void SoxBtn_Click(object sender, RoutedEventArgs e)
        {
            PrintDialog pr = new PrintDialog();
            pr.PrintQueue = new System.Printing.PrintQueue(new System.Printing.PrintServer(), "Microsoft Print To PDF");
            pr.PrintVisual(MainSp, "");
        }

        private void CsvBtn_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog fil = new SaveFileDialog();
            fil.Filter = "*.csv|*.csv";
            if (fil.ShowDialog() == true)
            {
                var client = ClientCb.SelectedItem as Client;
                if (client != null)
                {
                    string bill = $"ФИО:;{client.fio}\nТелефон:;{client.phone}\n";
                    bill += $"Период:;{SDp.SelectedDate.Value.ToString("d")}-{PDp.SelectedDate.Value.ToString("d")}\n";
                    bill += "Название услуги;Стоимость услуги\n";
                    foreach (var el in ServiceDg.ItemsSource)
                    {
                        var orser = el as OrderService;
                        bill += $"{orser.Service.name};{orser.Service.price}";
                    }
                    bill += $"Общая стоимость:;{ScoreLb.Text}";
                    File.WriteAllText(fil.FileName, bill);
                }
            }
        }
    }
}
