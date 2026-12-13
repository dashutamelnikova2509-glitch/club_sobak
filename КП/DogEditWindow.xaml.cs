using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace КП
{
    public partial class DogEditWindow : Window
    {
        private readonly int _ownerId;
        private readonly int? _dogId;
        private string _selectedPhotoPath = null;

        public DogEditWindow(int ownerId, int? dogId = null)
        {
            InitializeComponent();
            _ownerId = ownerId;
            _dogId = dogId;

            var breeds = DataServices.Instance.GetBreedsList();
            CbPoroda.ItemsSource = breeds;

            if (dogId.HasValue)
            {
                TbTitle.Text = "Редактирование собаки";
                LoadDog(dogId.Value);
            }
            else
            {
                DpDataRozhdeniya.SelectedDate = DateTime.Today.AddYears(-1);
            }
        }

        private void LoadDog(int dogId)
        {
            using (var db = new user50_dbEntities())
            {
                var dog = db.KURS_Sobaka.Find(dogId);
                if (dog == null) { MessageBox.Show("Собака не найдена."); Close(); return; }
                if (dog.Kod_vladeltsa != _ownerId) { MessageBox.Show("Это не ваша собака."); Close(); return; }

                TbKlichka.Text = dog.Klichka;
                CbPoroda.SelectedValue = dog.Kod_porody;
                DpDataRozhdeniya.SelectedDate = dog.Data_rozhdeniya;
                TbOkras.Text = dog.Okras;
                TbRodoslovnaya.Text = dog.Rodoslovnaya;
                _selectedPhotoPath = dog.PhotoPath;

                if (!string.IsNullOrEmpty(_selectedPhotoPath))
                {
                    string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _selectedPhotoPath);
                    if (File.Exists(fullPath))
                    {
                        ImgPreview.Source = new BitmapImage(new Uri(fullPath, UriKind.Absolute));
                    }
                }
            }
        }

        private void BtnSelectPhoto_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (openFileDialog.ShowDialog() == true)
            {
                string sourceFile = openFileDialog.FileName;
                string fileName = Path.GetFileName(sourceFile);

                string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                if (!Directory.Exists(imagesDir))
                    Directory.CreateDirectory(imagesDir);

                string destFile = Path.Combine(imagesDir, fileName);
                File.Copy(sourceFile, destFile, true);

                _selectedPhotoPath = Path.Combine("Images", fileName);
                ImgPreview.Source = new BitmapImage(new Uri(destFile, UriKind.Absolute));
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbKlichka.Text) || CbPoroda.SelectedValue == null || DpDataRozhdeniya.SelectedDate == null)
            {
                MessageBox.Show("Заполните обязательные поля (*).", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int porodaId = (int)CbPoroda.SelectedValue;
            DateTime data = DpDataRozhdeniya.SelectedDate.Value;

            Tuple<bool, string> result;
            if (_dogId.HasValue)
            {
                result = DataServices.Instance.UpdateDog(_dogId.Value, _ownerId,
                    TbKlichka.Text, porodaId, data, TbOkras.Text, TbRodoslovnaya.Text, _selectedPhotoPath);
            }
            else
            {
                result = DataServices.Instance.AddDog(_ownerId,
                    TbKlichka.Text, porodaId, data, TbOkras.Text, TbRodoslovnaya.Text, _selectedPhotoPath);
            }

            MessageBox.Show(result.Item2, result.Item1 ? "Успех" : "Ошибка",
                MessageBoxButton.OK, result.Item1 ? MessageBoxImage.Information : MessageBoxImage.Error);

            if (result.Item1)
            {
                DialogResult = true;
                Close();
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}