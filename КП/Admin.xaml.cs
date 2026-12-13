using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace КП
{
    public partial class Admin : Window
    {
        private readonly KURS_Polzovatel _currentUser;
        private string _currentSection = "dogs";

        public Admin(KURS_Polzovatel user)
        {
            InitializeComponent();
            _currentUser = user;
            string name = user.KURS_Vladelec != null ? user.KURS_Vladelec.Familiya + " " + user.KURS_Vladelec.Imya : user.Login;
            TbUser.Text = name + " (Администратор)";

            LoadSection("dogs");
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

        private void LoadSection(string section)
        {
            _currentSection = section;
            try
            {
                var ds = DataServices.Instance;
                Grid.ItemsSource = null;
                Grid.Columns.Clear();

                switch (section)
                {
                    case "dogs":
                        TbSection.Text = "Собаки";
                        var dogs = ds.GetDogs();
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Код", Binding = new System.Windows.Data.Binding("Kod_sobaki"), Width = 50 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Кличка", Binding = new System.Windows.Data.Binding("Klichka"), Width = 150 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Порода", Binding = new System.Windows.Data.Binding("Порода"), Width = 150 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Владелец", Binding = new System.Windows.Data.Binding("Владелец"), Width = 150 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Дата рождения", Binding = new System.Windows.Data.Binding("Дата_рождения"), Width = 100 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Окрас", Binding = new System.Windows.Data.Binding("Okras"), Width = 100 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Родословная", Binding = new System.Windows.Data.Binding("Rodoslovnaya"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });

                        Grid.ItemsSource = dogs.Select(d => new
                        {
                            d.Kod_sobaki,
                            d.Klichka,
                            Порода = d.KURS_Poroda != null ? d.KURS_Poroda.Nazvanie : "—",
                            Владелец = d.KURS_Vladelec != null ? d.KURS_Vladelec.Familiya : "—",
                            Дата_рождения = d.Data_rozhdeniya.ToShortDateString(),
                            d.Okras,
                            d.Rodoslovnaya
                        }).ToList();
                        TbCount.Text = dogs.Count + " записей";
                        break;

                    case "owners":
                        TbSection.Text = "Владельцы";
                        var owners = ds.GetOwners();

                        Grid.Columns.Add(new DataGridTextColumn { Header = "Код", Binding = new System.Windows.Data.Binding("Kod_vladeltsa"), Width = 50 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Фамилия", Binding = new System.Windows.Data.Binding("Familiya"), Width = 120 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Имя", Binding = new System.Windows.Data.Binding("Imya"), Width = 120 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Отчество", Binding = new System.Windows.Data.Binding("Otchestvo"), Width = 120 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Телефон", Binding = new System.Windows.Data.Binding("Telefon"), Width = 120 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Email", Binding = new System.Windows.Data.Binding("Email"), Width = 150 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Адрес", Binding = new System.Windows.Data.Binding("Adres"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });

                        Grid.ItemsSource = owners.ToList();
                        TbCount.Text = owners.Count + " записей";
                        break;

                    case "breeds":
                        TbSection.Text = "Породы";
                        var breeds = ds.GetBreeds();

                        Grid.Columns.Add(new DataGridTextColumn { Header = "Код", Binding = new System.Windows.Data.Binding("Kod_porody"), Width = 50 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Название породы", Binding = new System.Windows.Data.Binding("Nazvanie"), Width = 200 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Стандарт", Binding = new System.Windows.Data.Binding("Standart"), Width = 100 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Описание", Binding = new System.Windows.Data.Binding("Opisanie"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });

                        Grid.ItemsSource = breeds.ToList();
                        TbCount.Text = breeds.Count + " записей";
                        break;

                    case "exhibitions":
                        TbSection.Text = "Выставки";
                        var ex = ds.GetExhibitions();

                        Grid.Columns.Add(new DataGridTextColumn { Header = "Код", Binding = new System.Windows.Data.Binding("Kod_vystavki"), Width = 50 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Название выставки", Binding = new System.Windows.Data.Binding("Naimenovanie"), Width = 250 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Дата проведения", Binding = new System.Windows.Data.Binding("Дата_проведения"), Width = 120 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Место проведения", Binding = new System.Windows.Data.Binding("Mesto_provedeniya"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });

                        Grid.ItemsSource = ex.Select(x => new
                        {
                            x.Kod_vystavki,
                            x.Naimenovanie,
                            Дата_проведения = x.Data_provedeniya.ToShortDateString(),
                            x.Mesto_provedeniya
                        }).ToList();
                        TbCount.Text = ex.Count + " записей";
                        break;

                    case "results":
                        TbSection.Text = "Результаты";
                        var results = ds.GetResults();

                        Grid.Columns.Add(new DataGridTextColumn { Header = "Код", Binding = new System.Windows.Data.Binding("Kod_rezultata"), Width = 50 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Выставка", Binding = new System.Windows.Data.Binding("Выставка"), Width = 220 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Дата", Binding = new System.Windows.Data.Binding("Дата"), Width = 100 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Собака", Binding = new System.Windows.Data.Binding("Собака"), Width = 150 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Владелец", Binding = new System.Windows.Data.Binding("Владелец"), Width = 150 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Оценка", Binding = new System.Windows.Data.Binding("Otsenka"), Width = 100 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Место", Binding = new System.Windows.Data.Binding("Mesto"), Width = 80 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Комментарий", Binding = new System.Windows.Data.Binding("Kommentariy"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });

                        Grid.ItemsSource = results.Select(r => new
                        {
                            r.Kod_rezultata,
                            Выставка = r.KURS_Registratsiya?.KURS_Vystavka?.Naimenovanie ?? "—",
                            Дата = r.KURS_Registratsiya?.KURS_Vystavka?.Data_provedeniya.ToShortDateString() ?? "—",
                            Собака = r.KURS_Registratsiya?.KURS_Sobaka?.Klichka ?? "—",
                            Владелец = r.KURS_Registratsiya?.KURS_Sobaka?.KURS_Vladelec?.Familiya ?? "—",
                            r.Otsenka,
                            r.Mesto,
                            r.Kommentariy
                        }).ToList();
                        TbCount.Text = results.Count + " записей";
                        break;

                    case "users":
                        TbSection.Text = "Пользователи";
                        var users = ds.GetUsers();

                        Grid.Columns.Add(new DataGridTextColumn { Header = "Код", Binding = new System.Windows.Data.Binding("Kod_polzovatelya"), Width = 50 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Логин", Binding = new System.Windows.Data.Binding("Login"), Width = 150 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Роль", Binding = new System.Windows.Data.Binding("Роль"), Width = 150 });
                        Grid.Columns.Add(new DataGridTextColumn { Header = "Владелец", Binding = new System.Windows.Data.Binding("Владелец"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });

                        Grid.ItemsSource = users.Select(u => new
                        {
                            u.Kod_polzovatelya,
                            u.Login,
                            Роль = u.KURS_Rol != null ? u.KURS_Rol.Nazvanie_roli : "—",
                            Владелец = u.KURS_Vladelec != null ? u.KURS_Vladelec.Familiya : "—"
                        }).ToList();
                        TbCount.Text = users.Count + " записей";
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var fields = new Dictionary<string, string>();

            if (_currentSection == "dogs")
            {
                fields.Add("Kod_sobaki", ""); fields.Add("Klichka", ""); fields.Add("Kod_porody", "");
                fields.Add("Kod_vladeltsa", ""); fields.Add("Data_rozhdeniya", "2023-01-01");
                fields.Add("Okras", ""); fields.Add("Rodoslovnaya", "");
            }
            else if (_currentSection == "owners")
            {
                fields.Add("Kod_vladeltsa", ""); fields.Add("Familiya", ""); fields.Add("Imya", "");
                fields.Add("Otchestvo", ""); fields.Add("Telefon", ""); fields.Add("Email", ""); fields.Add("Adres", "");
            }
            else if (_currentSection == "breeds")
            {
                fields.Add("Kod_porody", ""); fields.Add("Nazvanie", ""); fields.Add("Opisanie", ""); fields.Add("Standart", "");
            }
            else if (_currentSection == "exhibitions")
            {
                fields.Add("Kod_vystavki", ""); fields.Add("Naimenovanie", ""); fields.Add("Data_provedeniya", "2027-01-01"); fields.Add("Mesto_provedeniya", "");
            }
            else if (_currentSection == "results")
            {
                fields.Add("Kod_registratsii", ""); fields.Add("Otsenka", ""); fields.Add("Mesto", ""); fields.Add("Kommentariy", "");
            }
            else if (_currentSection == "users")
            {
                MessageBox.Show("Для добавления пользователей лучше используйте окно регистрации.");
                return;
            }

            var win = new Edit("Добавление записи", fields);
            if (win.ShowDialog() == true)
            {
                try
                {
                    using (var db = new user50_dbEntities())
                    {
                        if (_currentSection == "dogs")
                        {
                            var item = new KURS_Sobaka
                            {
                                Klichka = win.Values["Klichka"],
                                Kod_porody = string.IsNullOrWhiteSpace(win.Values["Kod_porody"]) ? 1 : int.Parse(win.Values["Kod_porody"]),
                                Kod_vladeltsa = string.IsNullOrWhiteSpace(win.Values["Kod_vladeltsa"]) ? 1 : int.Parse(win.Values["Kod_vladeltsa"]),
                                Data_rozhdeniya = DateTime.Parse(win.Values["Data_rozhdeniya"]),
                                Okras = win.Values["Okras"],
                                Rodoslovnaya = win.Values["Rodoslovnaya"]
                            };
                            db.KURS_Sobaka.Add(item);
                        }
                        else if (_currentSection == "owners")
                        {
                            var item = new KURS_Vladelec
                            {
                                Familiya = win.Values["Familiya"],
                                Imya = win.Values["Imya"],
                                Otchestvo = win.Values["Otchestvo"],
                                Telefon = win.Values["Telefon"],
                                Email = win.Values["Email"],
                                Adres = win.Values["Adres"]
                            };
                            db.KURS_Vladelec.Add(item);
                        }
                        else if (_currentSection == "breeds")
                        {
                            var item = new KURS_Poroda
                            {
                                Nazvanie = win.Values["Nazvanie"],
                                Opisanie = win.Values["Opisanie"],
                                Standart = win.Values["Standart"]
                            };
                            db.KURS_Poroda.Add(item);
                        }
                        else if (_currentSection == "exhibitions")
                        {
                            var item = new KURS_Vystavka
                            {
                                Naimenovanie = win.Values["Naimenovanie"],
                                Data_provedeniya = DateTime.Parse(win.Values["Data_provedeniya"]),
                                Mesto_provedeniya = win.Values["Mesto_provedeniya"]
                            };
                            db.KURS_Vystavka.Add(item);
                        }
                        else if (_currentSection == "results")
                        {
                            if (string.IsNullOrWhiteSpace(win.Values["Kod_registratsii"]) ||
                                string.IsNullOrWhiteSpace(win.Values["Mesto"]))
                            {
                                MessageBox.Show("Поля «Код регистрации» и «Место» обязательны для заполнения.");
                                return;
                            }

                            var item = new KURS_Rezultat
                            {
                                Kod_registratsii = int.Parse(win.Values["Kod_registratsii"]),
                                Otsenka = win.Values["Otsenka"],
                                Mesto = int.Parse(win.Values["Mesto"]),
                                Kommentariy = win.Values["Kommentariy"]
                            };
                            db.KURS_Rezultat.Add(item);
                        }
                        db.SaveChanges();
                        LoadSection(_currentSection);
                    }
                }
                catch (Exception ex) { MessageBox.Show("Ошибка добавления: " + ex.Message); }
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (Grid.SelectedItem == null) { MessageBox.Show("Выберите строку для изменения."); return; }
            dynamic selected = Grid.SelectedItem;
            int id = 0;

            if (_currentSection == "dogs") id = selected.Kod_sobaki;
            else if (_currentSection == "owners") id = selected.Kod_vladeltsa;
            else if (_currentSection == "breeds") id = selected.Kod_porody;
            else if (_currentSection == "exhibitions") id = selected.Kod_vystavki;
            else if (_currentSection == "results") id = selected.Kod_rezultata;
            else if (_currentSection == "users") id = selected.Kod_polzovatelya;

            var fields = new Dictionary<string, string>();

            using (var db = new user50_dbEntities())
            {
                if (_currentSection == "dogs")
                {
                    var item = db.KURS_Sobaka.Find(id);
                    fields.Add("Kod_sobaki", item.Kod_sobaki.ToString()); fields.Add("Klichka", item.Klichka);
                    fields.Add("Kod_porody", item.Kod_porody.ToString()); fields.Add("Kod_vladeltsa", item.Kod_vladeltsa.ToString());
                    fields.Add("Data_rozhdeniya", item.Data_rozhdeniya.ToString("yyyy-MM-dd"));
                    fields.Add("Okras", item.Okras); fields.Add("Rodoslovnaya", item.Rodoslovnaya);
                }
                else if (_currentSection == "owners")
                {
                    var item = db.KURS_Vladelec.Find(id);
                    fields.Add("Kod_vladeltsa", item.Kod_vladeltsa.ToString()); fields.Add("Familiya", item.Familiya);
                    fields.Add("Imya", item.Imya); fields.Add("Otchestvo", item.Otchestvo);
                    fields.Add("Telefon", item.Telefon); fields.Add("Email", item.Email); fields.Add("Adres", item.Adres);
                }
                else if (_currentSection == "breeds")
                {
                    var item = db.KURS_Poroda.Find(id);
                    fields.Add("Kod_porody", item.Kod_porody.ToString()); fields.Add("Nazvanie", item.Nazvanie);
                    fields.Add("Opisanie", item.Opisanie); fields.Add("Standart", item.Standart);
                }
                else if (_currentSection == "exhibitions")
                {
                    var item = db.KURS_Vystavka.Find(id);
                    fields.Add("Kod_vystavki", item.Kod_vystavki.ToString()); fields.Add("Naimenovanie", item.Naimenovanie);
                    fields.Add("Data_provedeniya", item.Data_provedeniya.ToString("yyyy-MM-dd"));
                    fields.Add("Mesto_provedeniya", item.Mesto_provedeniya);
                }
                else if (_currentSection == "results")
                {
                    var item = db.KURS_Rezultat.Find(id);
                    fields.Add("Kod_registratsii", item.Kod_registratsii.ToString());
                    fields.Add("Otsenka", item.Otsenka);
                    fields.Add("Mesto", item.Mesto.ToString());
                    fields.Add("Kommentariy", item.Kommentariy);
                }
                else if (_currentSection == "users")
                {
                    var item = db.KURS_Polzovatel.Find(id);
                    fields.Add("Kod_polzovatelya", item.Kod_polzovatelya.ToString()); fields.Add("Login", item.Login);
                    fields.Add("Kod_roli", item.Kod_roli.ToString());
                }
            }

            var win = new Edit("Изменение записи", fields);
            if (win.ShowDialog() == true)
            {
                try
                {
                    using (var db = new user50_dbEntities())
                    {
                        if (_currentSection == "dogs")
                        {
                            var item = db.KURS_Sobaka.Find(id);
                            item.Klichka = win.Values["Klichka"]; item.Kod_porody = int.Parse(win.Values["Kod_porody"]);
                            item.Kod_vladeltsa = int.Parse(win.Values["Kod_vladeltsa"]); item.Data_rozhdeniya = DateTime.Parse(win.Values["Data_rozhdeniya"]);
                            item.Okras = win.Values["Okras"]; item.Rodoslovnaya = win.Values["Rodoslovnaya"];
                        }
                        else if (_currentSection == "owners")
                        {
                            var item = db.KURS_Vladelec.Find(id);
                            item.Familiya = win.Values["Familiya"]; item.Imya = win.Values["Imya"]; item.Otchestvo = win.Values["Otchestvo"];
                            item.Telefon = win.Values["Telefon"]; item.Email = win.Values["Email"]; item.Adres = win.Values["Adres"];
                        }
                        else if (_currentSection == "breeds")
                        {
                            var item = db.KURS_Poroda.Find(id);
                            item.Nazvanie = win.Values["Nazvanie"]; item.Opisanie = win.Values["Opisanie"]; item.Standart = win.Values["Standart"];
                        }
                        else if (_currentSection == "exhibitions")
                        {
                            var item = db.KURS_Vystavka.Find(id);
                            item.Naimenovanie = win.Values["Naimenovanie"]; item.Data_provedeniya = DateTime.Parse(win.Values["Data_provedeniya"]);
                            item.Mesto_provedeniya = win.Values["Mesto_provedeniya"];
                        }
                        else if (_currentSection == "results")
                        {
                            if (string.IsNullOrWhiteSpace(win.Values["Kod_registratsii"]) ||
                                string.IsNullOrWhiteSpace(win.Values["Mesto"]))
                            {
                                MessageBox.Show("Поля «Код регистрации» и «Место» обязательны для заполнения.");
                                return;
                            }

                            var item = db.KURS_Rezultat.Find(id);
                            item.Kod_registratsii = int.Parse(win.Values["Kod_registratsii"]);
                            item.Otsenka = win.Values["Otsenka"];
                            item.Mesto = int.Parse(win.Values["Mesto"]);
                            item.Kommentariy = win.Values["Kommentariy"];
                        }
                        db.SaveChanges();
                        LoadSection(_currentSection);
                    }
                }
                catch (Exception ex) { MessageBox.Show("Ошибка изменения: " + ex.Message); }
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (Grid.SelectedItem == null) { MessageBox.Show("Выберите строку для удаления."); return; }
            if (MessageBox.Show("Вы уверены, что хотите удалить запись?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

            dynamic selected = Grid.SelectedItem;
            int id = 0;

            if (_currentSection == "dogs") id = selected.Kod_sobaki;
            else if (_currentSection == "owners") id = selected.Kod_vladeltsa;
            else if (_currentSection == "breeds") id = selected.Kod_porody;
            else if (_currentSection == "exhibitions") id = selected.Kod_vystavki;
            else if (_currentSection == "results") id = selected.Kod_rezultata;
            else if (_currentSection == "users") id = selected.Kod_polzovatelya;

            try
            {
                using (var db = new user50_dbEntities())
                {
                    if (_currentSection == "dogs")
                    {
                        var item = db.KURS_Sobaka.Find(id); db.KURS_Sobaka.Remove(item);
                    }
                    else if (_currentSection == "owners")
                    {
                        var item = db.KURS_Vladelec.Find(id); db.KURS_Vladelec.Remove(item);
                    }
                    else if (_currentSection == "breeds")
                    {
                        var item = db.KURS_Poroda.Find(id); db.KURS_Poroda.Remove(item);
                    }
                    else if (_currentSection == "exhibitions")
                    {
                        var item = db.KURS_Vystavka.Find(id); db.KURS_Vystavka.Remove(item);
                    }
                    else if (_currentSection == "results")
                    {
                        var item = db.KURS_Rezultat.Find(id); db.KURS_Rezultat.Remove(item);
                    }
                    else if (_currentSection == "users")
                    {
                        if (id == 1) { MessageBox.Show("Нельзя удалить главного администратора!"); return; }
                        var item = db.KURS_Polzovatel.Find(id); db.KURS_Polzovatel.Remove(item);
                    }
                    db.SaveChanges();
                    LoadSection(_currentSection);
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка удаления: " + ex.Message + "\nВозможно, запись связана с другими таблицами."); }
        }
    }
}