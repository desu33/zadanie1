using zadanie1.Klas;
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
using zadanie1.Pages;

namespace zadanie1.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void SignInClick(object sender, RoutedEventArgs e)
        {
            var CurrentUser = AppData.db.User.FirstOrDefault(
                u => u.Login == LoginTextBox.Text && u.Pas == PasswordTextBox.Text);
            if (CurrentUser == null)
            {
                MessageBox.Show("Такого пользователя нет в БД");
            }
            else
            {
                switch (CurrentUser.IDRole)
                {
                    case 1:
                        NavigationService.Navigate(new AdminPage());
                        break;
                    case 2:
                        NavigationService.Navigate(new WelcomePage());
                        break;
                }
            }
        }
    }
}
