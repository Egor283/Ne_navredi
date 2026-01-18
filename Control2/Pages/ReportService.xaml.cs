using LiveCharts;
using LiveCharts.Wpf;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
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
    /// Логика взаимодействия для ReportService.xaml
    /// </summary>
    public partial class ReportService : Page
    {
        public ReportService()
        {
            InitializeComponent();
            loadData();
        }

        private void loadData()
        {
            OtDp.SelectedDate = DateTime.Now;
            DoDp.SelectedDate = DateTime.Now;
        }

        public class ServiceCount
        {
            public string date { get; set; }
            public int count { get; set; }
        }

        private void Graf()
        {
            var start = OtDp.SelectedDate;
            var end = DoDp.SelectedDate;
            var date = start;
            List<int> st = new List<int>();
            var orders = BD.OrderService.ToList();
            while (date <= end)
            {
                int count = 0;
                foreach (var i in orders)
                {
                    if (i.Order.dateStart.Date == date.Value.Date)
                    {
                        count += 1;
                    }
                }
                st.Add(count);
                date = date.Value.AddDays(1);
            }

            var series = new SeriesCollection()
            {
                new ColumnSeries {Values = new ChartValues<int>{ }, Title="Кол-во услуг" }
            };
            foreach (int i in st)
            {
                series[0].Values.Add(i);
            }
            Chart.Series = series;

            List<string> labels = new List<string>();
            date = start;
            var cul = new CultureInfo("Ru-ru");
            while (date < end)
            {
                string day = cul.DateTimeFormat.GetAbbreviatedDayName(date.Value.DayOfWeek);
                day += "\n" + date.Value.ToString("dd.MM");
                labels.Add(day);
                date = date.Value.AddDays(1);
            }
            Chart.AxisX.Clear();
            Chart.AxisX.Add(new Axis { Labels = labels, Separator = new LiveCharts.Wpf.Separator { Step = 1 } });
        }

        private void Table()
        {
            var start = OtDp.SelectedDate;
            var end = DoDp.SelectedDate;
            var date = start;
            var data = new List<ServiceCount>();
            var orders = BD.OrderService.ToList();
            while (date <= end)
            {
                int count = 0;
                foreach (var i in orders)
                {
                    if (i.Order.dateStart.Date == date.Value.Date)
                    {
                        count += 1;
                    }
                }
                data.Add(new ServiceCount() {date = date.Value.ToString("d"), count = count });
                date = date.Value.AddDays(1);
            }
            Dg.ItemsSource = data;
        }

        private void FedBtn_Click(object sender, RoutedEventArgs e)
        {
            Process.Start("https://rpn.gov.ru/fkko/");
        }

        private void VeiwGrafBtn_Click(object sender, RoutedEventArgs e)
        {
            Graf();
            Chart.Visibility = Visibility.Visible;
            Dg.Visibility = Visibility.Collapsed;
        }

        private void SaveGrafBtn_Click(object sender, RoutedEventArgs e)
        {
            Graf();
            Chart.Visibility = Visibility.Visible;
            Dg.Visibility = Visibility.Collapsed;
            PrintDialog pr = new PrintDialog();
            pr.PrintQueue = new System.Printing.PrintQueue(new System.Printing.PrintServer(), "Microsoft Print To PDF");
            pr.PrintVisual(Sp, "");
        }

        private void VeiwTabBtn_Click(object sender, RoutedEventArgs e)
        {
            Table();
            Chart.Visibility = Visibility.Collapsed;
            Dg.Visibility = Visibility.Visible;
        }

        private void SaveTabBtn_Click(object sender, RoutedEventArgs e)
        {
            Table();
            Chart.Visibility = Visibility.Collapsed;
            Dg.Visibility = Visibility.Visible;
            PrintDialog pr = new PrintDialog();
            pr.PrintQueue = new System.Printing.PrintQueue(new System.Printing.PrintServer(), "Microsoft Print To PDF");
            pr.PrintVisual(Sp, "");
        }

        private void SaveTabGrafBtn_Click(object sender, RoutedEventArgs e)
        {
            Table();
            Graf();
            Chart.Visibility = Visibility.Visible;
            Dg.Visibility = Visibility.Visible;
            PrintDialog pr = new PrintDialog();
            pr.PrintQueue = new System.Printing.PrintQueue(new System.Printing.PrintServer(), "Microsoft Print To PDF");
            pr.PrintVisual(Sp, "");
        }
    }
}
