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
    /// Логика взаимодействия для Auth.xaml
    /// </summary>
    public partial class Auth : Page
    {
        bool cap = false;
        public Auth()
        {
            InitializeComponent();
        }

        void Captcha()
        {
            cap = true;
            Can.Visibility = Visibility;
            MainSlider.Visibility = Visibility;
            Random ran = new Random();
            int x = ran.Next(200);
            Canvas.SetLeft(Frog, x);
            MainSlider.Value = x;
        }

        private void OkBtn_Click(object sender, RoutedEventArgs e)
        {
            var user = BD.User.FirstOrDefault(el => el.login == LogTb.Text && el.password == PasTb.Password);
            if (user != null && cap == false)
            {
                fio = user.name + " " + user.patronymic + " " + user.lastname;
                if (user.Role.name == "Admin")
                {
                    NavigationService.Navigate(new Admin());
                }
                else if (user.Role.name == "Laborant")
                {
                    NavigationService.Navigate(new Laborant());
                }
                else if (user.Role.name == "ExLaborant")
                {
                    NavigationService.Navigate(new ExLaborant());
                }
                else if (user.Role.name == "Bookkeeper")
                {
                    NavigationService.Navigate(new Bookkeper());
                }
            }
            else if (user != null && cap != false)
            {
                if (MainSlider.Value > 470 && MainSlider.Value < 490)
                {
                    fio = user.name + " " + user.patronymic + " " + user.lastname;
                    if (user.Role.name == "Admin")
                    {
                        NavigationService.Navigate(new Admin());
                    }
                    else if (user.Role.name == "Laborant")
                    {
                        NavigationService.Navigate(new Laborant());
                    }
                    else if (user.Role.name == "ExLaborant")
                    {
                        NavigationService.Navigate(new ExLaborant());
                    }
                    else if (user.Role.name == "Bookkeeper")
                    {
                        NavigationService.Navigate(new Bookkeper());
                    }
                }
                else
                {
                    Captcha();
                }
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль");
                Captcha();
            }
        }

        private void MainSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            Canvas.SetLeft(Frog, MainSlider.Value);
        }
    }
}
