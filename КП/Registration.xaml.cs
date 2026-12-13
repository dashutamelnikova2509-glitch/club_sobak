using System;
using System.Net.NetworkInformation;
using System.Windows;
using System.Windows.Media;
using КП;

namespace КП
{
    public partial class Registration : Window
    {
        public Registration()
        {
            InitializeComponent();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            TbStatus.Foreground = (Brush)FindResource("DangerBrush");
            TbStatus.Text = "";

            if (PbPassword.Password != PbPassword2.Password)
            {
                TbStatus.Text = "Пароли не совпадают.";
                return;
            }

            try
            {
                var result = DataServices.Instance.RegisterUser(
                    TbLogin.Text.Trim(), PbPassword.Password,
                    TbFamiliya.Text.Trim(), TbImya.Text.Trim(),
                    TbOtchestvo.Text.Trim(), TbTelefon.Text.Trim(),
                    TbEmail.Text.Trim());

                if (!result.Item1)
                {
                    TbStatus.Text = result.Item2;
                    return;
                }

                MessageBox.Show("Регистрация успешна! Теперь вы можете войти.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);

                MainWindow loginWindow = new MainWindow();

                loginWindow.Show();

                this.Close();
            }
            catch (Exception ex)
            {
                TbStatus.Text = "Ошибка БД: " + ex.Message;
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
           MainWindow main = new MainWindow();
           main.Show();
           this.Close();
        }
    }
}