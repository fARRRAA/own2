using OwnDemo2.DataBase;
using OwnDemo2.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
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

namespace OwnDemo2.Dialogs
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            LoginText.Text = "admin";
            PasswordText.Password = "admin";
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginText.Text;
            var password = PasswordText.Password;
            var check = ConnectionDb.db.User.FirstOrDefault(x => x.login == login && x.password == password);
            if (check == null)
            {
                MessageBox.Show("неправлиьнй логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            CurrentUser.user = check;
            var mw = new MainWindow();
            if (check.roleId == 1)
            {
                mw.MainFrame.NavigationService.Navigate(new AdminPage());
            }
            if (check.roleId == 2)
            {
                mw.MainFrame.NavigationService.Navigate(new ManagerPage());
            }
            if (check.roleId == 3)
            {
                mw.MainFrame.NavigationService.Navigate(new ClientPage());
            }
            if (check.roleId == 4)
            {
                mw.MainFrame.NavigationService.Navigate(new GuestPage());
                CurrentUser.user = new User() { fullName = "Гость", login = "Гость", roleId = 4 };
            }
            mw.Show();
            Close();
        }

        private void GuestBtn_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.user = new User() { fullName = "Гость", login = "Гость", roleId = 4 };

            var mw = new MainWindow();

            mw.MainFrame.NavigationService.Navigate(new GuestPage());

            mw.Show();
            Close();

        }
    }
}
