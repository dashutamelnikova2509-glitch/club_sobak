using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace КП
{
    public partial class DogInfoWindow : Window
    {
        private KURS_Sobaka _dog;
        private bool _isOwner;
        private int _currentOwnerId;

        public DogInfoWindow(KURS_Sobaka dog, bool isOwner, int currentOwnerId)
        {
            InitializeComponent();
            _dog = dog;
            _isOwner = isOwner;
            _currentOwnerId = currentOwnerId;

            TbTitle.Text = dog.Klichka;

            // Загрузка фото
            if (!string.IsNullOrEmpty(dog.PhotoPath))
            {
                try
                {
                    string fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dog.PhotoPath);
                    if (System.IO.File.Exists(fullPath))
                    {
                        ImgDog.Source = new BitmapImage(new Uri(fullPath, UriKind.Absolute));
                    }
                    else
                    {
                        ImgDog.Visibility = Visibility.Collapsed;
                    }
                }
                catch { ImgDog.Visibility = Visibility.Collapsed; }
            }
            else
            {
                ImgDog.Visibility = Visibility.Collapsed;
            }

            AddInfoRow("Порода", dog.KURS_Poroda?.Nazvanie ?? "—");
            AddInfoRow("Дата рождения", dog.Data_rozhdeniya.ToShortDateString());
            AddInfoRow("Возраст", CalculateAge(dog.Data_rozhdeniya) + " лет");
            AddInfoRow("Окрас", dog.Okras ?? "—");
            AddInfoRow("Родословная", dog.Rodoslovnaya ?? "—");

            if (dog.KURS_Vladelec != null)
            {
                AddInfoRow("Владелец", $"{dog.KURS_Vladelec.Familiya} {dog.KURS_Vladelec.Imya} {dog.KURS_Vladelec.Otchestvo}");
                AddInfoRow("Телефон", dog.KURS_Vladelec.Telefon ?? "—");
                AddInfoRow("Email", dog.KURS_Vladelec.Email ?? "—");
                AddInfoRow("Адрес", dog.KURS_Vladelec.Adres ?? "—");
            }

            if (_isOwner)
                BtnEdit.Visibility = Visibility.Visible;
            else
                BtnAdopt.Visibility = Visibility.Visible;
        }

        private void AddInfoRow(string label, string value)
        {
            var sp = new StackPanel { Margin = new Thickness(0, 0, 0, 12) };
            sp.Children.Add(new TextBlock
            {
                Text = label,
                FontWeight = FontWeights.SemiBold,
                Foreground = System.Windows.Media.Brushes.Gray,
                FontSize = 12
            });
            sp.Children.Add(new TextBlock
            {
                Text = value,
                FontSize = 14,
                TextWrapping = TextWrapping.Wrap
            });
            InfoPanel.Children.Add(sp);
        }

        private int CalculateAge(DateTime birthDate)
        {
            var today = DateTime.Today;
            var age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;
            return age;
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var win = new DogEditWindow(_currentOwnerId, _dog.Kod_sobaki);
            if (win.ShowDialog() == true)
            {
                DialogResult = true;
                Close();
            }
        }

        private void BtnAdopt_Click(object sender, RoutedEventArgs e)
        {
            var result = DataServices.Instance.CreateAdoptionRequest(_dog.Kod_sobaki, _currentOwnerId, "Хочу усыновить");
            MessageBox.Show(result.Item2, result.Item1 ? "Успех" : "Ошибка",
                MessageBoxButton.OK, result.Item1 ? MessageBoxImage.Information : MessageBoxImage.Error);

            if (result.Item1)
            {
                DialogResult = true;
                Close();
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e) => Close();
    }
}