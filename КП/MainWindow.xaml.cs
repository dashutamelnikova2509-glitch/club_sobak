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

namespace КП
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
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            TbError.Text = "";
            string login = TbLogin.Text.Trim();
            string password = PbPassword.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                TbError.Text = "Введите логин и пароль.";
                return;
            }

            try
            {
                var user = DataServices.Instance.Authenticate(login, password);
                if (user == null)
                {
                    TbError.Text = "Неверный логин или пароль.";
                    return;
                }
                if (user.Kod_roli == 1)
                {
                    var admin = new Admin(user);
                    admin.Show();
                }
                else if (user.Kod_roli == 2)
                {
                    var ownerWindow = new OwnerWindow(user);
                    ownerWindow.Show();
                }
                else
                {
                    MessageBox.Show("Неизвестная роль пользователя.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                Close();
            }
            catch (Exception ex)
            {
                TbError.Text = "Ошибка БД: " + ex.Message;
            }
        }

        private void LinkRegister_Click(object sender, RoutedEventArgs e)
        {
            new Registration().Show();
            Close();

        }
    }
}
