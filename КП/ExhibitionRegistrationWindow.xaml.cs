using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace КП
{
    public partial class ExhibitionRegistrationWindow : Window
    {
        private readonly int _exhibitionId;
        private readonly List<KURS_Sobaka> _dogs;

        public ExhibitionRegistrationWindow(int exhibitionId, string exhibitionName, List<KURS_Sobaka> dogs)
        {
            InitializeComponent();
            _exhibitionId = exhibitionId;
            _dogs = dogs;

            TbExhibitionInfo.Text = $"Выставка: {exhibitionName}";
            LbDogs.ItemsSource = _dogs.Select(d => new
            {
                d.Kod_sobaki,
                DisplayName = $"{d.Klichka} ({d.KURS_Poroda?.Nazvanie})"
            }).ToList();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            dynamic selected = LbDogs.SelectedItem;
            if (selected == null)
            {
                MessageBox.Show("Выберите собаку из списка.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int dogId = selected.Kod_sobaki;
            var result = DataServices.Instance.RegisterDogForExhibition(dogId, _exhibitionId);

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