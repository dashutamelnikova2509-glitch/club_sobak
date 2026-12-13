using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace КП
{
    public partial class DogCard : UserControl
    {
        public DogCard()
        {
            InitializeComponent();
            this.DataContextChanged += DogCard_DataContextChanged;
        }

        private void DogCard_DataContextChanged(object sender, System.Windows.DependencyPropertyChangedEventArgs e)
        {
            LoadImage();
        }

        private void LoadImage()
        {
            dynamic data = this.DataContext;
            if (data == null) return;

            try
            {
                string photoPath = data.PhotoPath as string;

                if (!string.IsNullOrWhiteSpace(photoPath))
                {
                    string normalizedPath = photoPath.Replace('/', '\\');
                    string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, normalizedPath);
                    if (File.Exists(fullPath))
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();

                        DogImage.Source = bitmap;
                        PlaceholderIcon.Visibility = System.Windows.Visibility.Collapsed;
                        return;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"Файл не найден: {fullPath}");
                    }
                }
                DogImage.Source = null;
                PlaceholderIcon.Visibility = System.Windows.Visibility.Visible;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки фото: {ex.Message}");
                DogImage.Source = null;
                PlaceholderIcon.Visibility = System.Windows.Visibility.Visible;
            }
        }

        private void Card_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var ownerWindow = Window.GetWindow(this) as OwnerWindow;
            if (ownerWindow != null)
            {
                ownerWindow.OpenDogInfoFromCard(this.DataContext);
            }
        }
    }
}