using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace КП
{
    public partial class OwnerWindow : Window
    {
        private readonly KURS_Polzovatel _currentUser;
        private readonly int _ownerId;
        private string _currentSection = "mydogs";

        public OwnerWindow(KURS_Polzovatel user)
        {
            InitializeComponent();
            _currentUser = user;
            _ownerId = user.Kod_vladeltsa ?? 0;

            string name = user.KURS_Vladelec != null
                ? user.KURS_Vladelec.Familiya + " " + user.KURS_Vladelec.Imya
                : user.Login;
            TbUser.Text = name + " (Владелец)";

            LoadSection("mydogs");
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            Close();
        }

        private void Menu_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn != null && btn.Tag != null)
                LoadSection(btn.Tag.ToString());
        }

        public void OpenDogInfoFromCard(object dataContext)
        {
            if (dataContext == null) return;
            dynamic data = dataContext;
            KURS_Sobaka dog = data.SourceDog as KURS_Sobaka;
            if (dog == null) return;

            bool isOwner = dog.Kod_vladeltsa == _ownerId;

            var win = new DogInfoWindow(dog, isOwner, _ownerId);
            win.Owner = this;
            if (win.ShowDialog() == true)
            {
                LoadSection(_currentSection);
            }
        }

        private void LoadSection(string section, string searchText = "")
        {
            _currentSection = section;
            try
            {
                var ds = DataServices.Instance;
                CardsPanel.Children.Clear();
                Grid.ItemsSource = null;
                Grid.Columns.Clear();

                CardsScrollViewer.Visibility = Visibility.Collapsed;
                Grid.Visibility = Visibility.Collapsed;
                ActionPanel.Visibility = Visibility.Collapsed;
                BtnAddDog.Visibility = Visibility.Collapsed;
                BtnEditDog.Visibility = Visibility.Collapsed;
                BtnAction.Visibility = Visibility.Collapsed;

                switch (section)
                {
                    case "mydogs":
                        TbSection.Text = "Мои собаки";
                        var myDogs = ds.GetMyDogs(_ownerId);
                        if (!string.IsNullOrWhiteSpace(searchText))
                            myDogs = myDogs.Where(d => d.Klichka.ToLower().Contains(searchText.ToLower())).ToList();

                        foreach (var dog in myDogs)
                        {
                            var card = new DogCard();
                            card.DataContext = new
                            {
                                dog.Kod_sobaki,
                                dog.Klichka,
                                PorodaNazvanie = dog.KURS_Poroda?.Nazvanie ?? "—",
                                VladelecFIO = dog.KURS_Vladelec != null ? dog.KURS_Vladelec.Familiya + " " + dog.KURS_Vladelec.Imya : "—",
                                dog.Data_rozhdeniya,
                                dog.Okras,
                                dog.Rodoslovnaya,
                                dog.PhotoPath,
                                SourceDog = dog
                            };
                            CardsPanel.Children.Add(card);
                        }

                        CardsScrollViewer.Visibility = Visibility.Visible;
                        TbCount.Text = $"{myDogs.Count} записей";
                        ActionPanel.Visibility = Visibility.Visible;
                        BtnAddDog.Visibility = Visibility.Visible;
                        break;

                    case "catalog":
                        TbSection.Text = "Каталог собак";
                        var allDogs = ds.GetAllDogs();
                        if (!string.IsNullOrWhiteSpace(searchText))
                            allDogs = allDogs.Where(d => d.Klichka.ToLower().Contains(searchText.ToLower())).ToList();

                        foreach (var dog in allDogs)
                        {
                            var card = new DogCard();
                            card.DataContext = new
                            {
                                dog.Kod_sobaki,
                                dog.Klichka,
                                PorodaNazvanie = dog.KURS_Poroda?.Nazvanie ?? "—",
                                VladelecFIO = dog.KURS_Vladelec != null ? dog.KURS_Vladelec.Familiya + " " + dog.KURS_Vladelec.Imya : "—",
                                dog.Data_rozhdeniya,
                                dog.Okras,
                                dog.Rodoslovnaya,
                                dog.PhotoPath,
                                SourceDog = dog
                            };
                            CardsPanel.Children.Add(card);
                        }

                        CardsScrollViewer.Visibility = Visibility.Visible;
                        TbCount.Text = $"{allDogs.Count} записей";
                        break;

                    case "exhibitions":
                        TbSection.Text = "Выставки";
                        var exhibitions = ds.GetExhibitionsList();

                        Grid.Columns.Add(new DataGridTextColumn { Header = "Код", Binding = new Binding("Kod_vystavki"), Width = 50 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Название", Binding = new Binding("Naimenovanie"), Width = 250 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Дата проведения", Binding = new Binding("Data_provedeniya"), Width = 120 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Место", Binding = new Binding("Mesto_provedeniya"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });

                        Grid.ItemsSource = exhibitions.Select(x => new
                        {
                            x.Kod_vystavki,
                            x.Naimenovanie,
                            Data_provedeniya = x.Data_provedeniya.ToShortDateString(),
                            x.Mesto_provedeniya
                        }).ToList();

                        Grid.Visibility = Visibility.Visible;
                        TbCount.Text = $"{exhibitions.Count} записей";
                        ActionPanel.Visibility = Visibility.Visible;
                        BtnAction.Visibility = Visibility.Visible;
                        BtnAction.Content = "Зарегистрировать собаку";
                        break;

                    case "myapps":
                        TbSection.Text = "Мои заявки";
                        var apps = ds.GetMyApplications(_ownerId);

                        Grid.Columns.Add(new DataGridTextColumn { Header = "Код", Binding = new Binding("Kod_registratsii"), Width = 50 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Собака", Binding = new Binding("Собака"), Width = 150 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Выставка", Binding = new Binding("Выставка"), Width = 200 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Дата заявки", Binding = new Binding("Data_zayavki"), Width = 120 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Статус", Binding = new Binding("Status"), Width = 150 });

                        Grid.ItemsSource = apps.Select(r => new
                        {
                            r.Kod_registratsii,
                            Собака = r.KURS_Sobaka?.Klichka ?? "—",
                            Выставка = r.KURS_Vystavka?.Naimenovanie ?? "—",
                            Data_zayavki = r.Data_zayavki.ToShortDateString(),
                            r.Status
                        }).ToList();

                        Grid.Visibility = Visibility.Visible;
                        TbCount.Text = $"{apps.Count} заявок";
                        break;

                    case "results":
                        TbSection.Text = "Результаты выставок";
                        var results = ds.GetMyResults(_ownerId);

                        Grid.Columns.Add(new DataGridTextColumn { Header = "Выставка", Binding = new Binding("Выставка"), Width = 200 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Собака", Binding = new Binding("Собака"), Width = 150 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Место", Binding = new Binding("Mesto"), Width = 80 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Оценка", Binding = new Binding("Otsenka"), Width = 100 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Комментарий", Binding = new Binding("Kommentariy"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });

                        Grid.ItemsSource = results.Select(r => new
                        {
                            Выставка = r.KURS_Registratsiya?.KURS_Vystavka?.Naimenovanie ?? "—",
                            Собака = r.KURS_Registratsiya?.KURS_Sobaka?.Klichka ?? "—",
                            r.Mesto,
                            r.Otsenka,
                            r.Kommentariy
                        }).ToList();

                        Grid.Visibility = Visibility.Visible;
                        TbCount.Text = $"{results.Count} результатов";
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(_currentSection)) return;
            if (_currentSection == "mydogs" || _currentSection == "catalog")
            {
                LoadSection(_currentSection, TbSearch.Text.Trim());
            }
        }

        private void BtnAddDog_Click(object sender, RoutedEventArgs e)
        {
            var win = new DogEditWindow(_ownerId);
            if (win.ShowDialog() == true) LoadSection("mydogs");
        }

        private void BtnAction_Click(object sender, RoutedEventArgs e)
        {
            if (_currentSection == "exhibitions")
            {
                dynamic selectedExhibition = Grid.SelectedItem;
                if (selectedExhibition == null)
                {
                    MessageBox.Show("Выберите выставку из списка.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int exhibitionId = selectedExhibition.Kod_vystavki;
                string exhibitionName = selectedExhibition.Naimenovanie;

                var myDogs = DataServices.Instance.GetMyDogs(_ownerId);
                if (myDogs.Count == 0)
                {
                    MessageBox.Show("У вас нет зарегистрированных собак. Сначала добавьте собаку.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var regWindow = new ExhibitionRegistrationWindow(exhibitionId, exhibitionName, myDogs);
                if (regWindow.ShowDialog() == true)
                {
                    LoadSection("myapps");
                }
            }
        }
    }
}