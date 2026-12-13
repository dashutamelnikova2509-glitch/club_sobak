using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;

namespace КП
{
    public class DataServices
    {
        public static DataServices Instance { get; } = new DataServices();
        private DataServices() { }

        private user50_dbEntities GetDb()
        {
            return new user50_dbEntities();
        }

        public KURS_Polzovatel Authenticate(string login, string password)
        {
            using (var db = GetDb())
            {
                var hash = PasswordHasher.Hash(password);
                return db.KURS_Polzovatel
                         .Include(u => u.KURS_Rol)
                         .Include(u => u.KURS_Vladelec)
                         .FirstOrDefault(u => u.Login == login && u.Parol_hash == hash);
            }
        }

        public Tuple<bool, string> RegisterUser(string login, string password, string familiya, string imya, string otchestvo, string telefon, string email)
        {
            if (string.IsNullOrWhiteSpace(login) || login.Length < 3)
                return Tuple.Create(false, "Логин должен быть не менее 3 символов.");
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                return Tuple.Create(false, "Пароль должен быть не менее 6 символов.");

            using (var db = GetDb())
            {
                if (db.KURS_Polzovatel.Any(u => u.Login == login))
                    return Tuple.Create(false, "Пользователь с таким логином уже существует.");

                var owner = new KURS_Vladelec
                {
                    Familiya = familiya,
                    Imya = imya,
                    Otchestvo = otchestvo,
                    Telefon = telefon,
                    Email = email
                };
                db.KURS_Vladelec.Add(owner);
                db.SaveChanges();
                var user = new KURS_Polzovatel
                {
                    Login = login,
                    Parol_hash = PasswordHasher.Hash(password),
                    Kod_roli = 2,
                    Kod_vladeltsa = owner.Kod_vladeltsa
                };
                db.KURS_Polzovatel.Add(user);
                db.SaveChanges();

                return Tuple.Create(true, "Регистрация успешна.");
            }
        }

        public List<KURS_Sobaka> GetMyDogs(int ownerId)
        {
            using (var db = GetDb())
            {
                return db.KURS_Sobaka
                         .Include(d => d.KURS_Poroda)
                         .Include(d => d.KURS_Vladelec)
                         .Where(d => d.Kod_vladeltsa == ownerId)
                         .OrderBy(d => d.Klichka)
                         .ToList();
            }
        }

        public List<KURS_Sobaka> GetAllDogs()
        {
            using (var db = GetDb())
            {
                return db.KURS_Sobaka
                         .Include(d => d.KURS_Poroda)
                         .Include(d => d.KURS_Vladelec)
                         .OrderBy(d => d.Klichka)
                         .ToList();
            }
        }

        public Tuple<bool, string> AddDog(int ownerId, string klichka, int porodaId, DateTime dataRozhdeniya, string okras, string rodoslovnaya, string photoPath)
        {
            using (var db = GetDb())
            {
                if (string.IsNullOrWhiteSpace(klichka))
                    return Tuple.Create(false, "Кличка не может быть пустой.");
                if (klichka.Length > 50)
                    return Tuple.Create(false, "Кличка слишком длинная (макс. 50 символов).");

                if (!db.KURS_Poroda.Any(p => p.Kod_porody == porodaId))
                    return Tuple.Create(false, "Выбранная порода не найдена.");

                var dog = new KURS_Sobaka
                {
                    Klichka = klichka.Trim(),
                    Kod_porody = porodaId,
                    Kod_vladeltsa = ownerId,
                    Data_rozhdeniya = dataRozhdeniya,
                    Okras = okras?.Trim(),
                    Rodoslovnaya = rodoslovnaya?.Trim(),
                    PhotoPath = photoPath
                };
                db.KURS_Sobaka.Add(dog);
                db.SaveChanges();
                return Tuple.Create(true, "Собака успешно добавлена.");
            }
        }

        public Tuple<bool, string> UpdateDog(int dogId, int ownerId, string klichka, int porodaId, DateTime dataRozhdeniya, string okras, string rodoslovnaya, string photoPath)
        {
            using (var db = GetDb())
            {
                var dog = db.KURS_Sobaka.Find(dogId);
                if (dog == null) return Tuple.Create(false, "Собака не найдена.");
                if (dog.Kod_vladeltsa != ownerId) return Tuple.Create(false, "Вы не можете редактировать чужую собаку.");
                if (string.IsNullOrWhiteSpace(klichka)) return Tuple.Create(false, "Кличка не может быть пустой.");

                dog.Klichka = klichka.Trim();
                dog.Kod_porody = porodaId;
                dog.Data_rozhdeniya = dataRozhdeniya;
                dog.Okras = okras?.Trim();
                dog.Rodoslovnaya = rodoslovnaya?.Trim();
                dog.PhotoPath = photoPath;

                db.SaveChanges();
                return Tuple.Create(true, "Данные собаки обновлены.");
            }
        }

        public List<KURS_Poroda> GetBreedsList()
        {
            using (var db = GetDb())
            {
                return db.KURS_Poroda.OrderBy(p => p.Nazvanie).ToList();
            }
        }

        public List<KURS_Vystavka> GetExhibitionsList()
        {
            using (var db = GetDb())
            {
                return db.KURS_Vystavka.OrderBy(e => e.Data_provedeniya).ToList();
            }
        }

        public Tuple<bool, string> RegisterDogForExhibition(int dogId, int exhibitionId)
        {
            using (var db = GetDb())
            {
                var exhibition = db.KURS_Vystavka.Find(exhibitionId);
                if (exhibition == null) return Tuple.Create(false, "Выставка не найдена.");
                if (exhibition.Data_provedeniya < DateTime.Now)
                    return Tuple.Create(false, "Регистрация на эту выставку уже закрыта.");

                var dog = db.KURS_Sobaka.Find(dogId);
                if (dog == null) return Tuple.Create(false, "Собака не найдена.");

                bool isBreedAllowed = db.KURS_Dopusk_porody
                    .Any(d => d.Kod_vystavki == exhibitionId && d.Kod_porody == dog.Kod_porody);

                bool hasAnyLimits = db.KURS_Dopusk_porody.Any(d => d.Kod_vystavki == exhibitionId);
                if (hasAnyLimits && !isBreedAllowed)
                    return Tuple.Create(false, "Порода вашей собаки не допущена к этой выставке.");

                bool alreadyRegistered = db.KURS_Registratsiya
                    .Any(r => r.Kod_sobaki == dogId && r.Kod_vystavki == exhibitionId);
                if (alreadyRegistered)
                    return Tuple.Create(false, "Эта собака уже зарегистрирована на данную выставку.");

                var reg = new KURS_Registratsiya
                {
                    Kod_sobaki = dogId,
                    Kod_vystavki = exhibitionId,
                    Data_zayavki = DateTime.Now,
                    Status = "Заявка"
                };
                db.KURS_Registratsiya.Add(reg);
                db.SaveChanges();

                return Tuple.Create(true, "Заявка успешно подана!");
            }
        }

        public List<KURS_Registratsiya> GetMyApplications(int ownerId)
        {
            using (var db = GetDb())
            {
                return db.KURS_Registratsiya
                         .Include(r => r.KURS_Sobaka)
                         .Include(r => r.KURS_Vystavka)
                         .Where(r => r.KURS_Sobaka.Kod_vladeltsa == ownerId)
                         .OrderByDescending(r => r.Data_zayavki)
                         .ToList();
            }
        }

        public List<KURS_Rezultat> GetMyResults(int ownerId)
        {
            using (var db = GetDb())
            {
                return db.KURS_Rezultat
                         .Include(r => r.KURS_Registratsiya.KURS_Sobaka)
                         .Include(r => r.KURS_Registratsiya.KURS_Vystavka)
                         .Where(r => r.KURS_Registratsiya.KURS_Sobaka.Kod_vladeltsa == ownerId)
                         .OrderByDescending(r => r.KURS_Registratsiya.KURS_Vystavka.Data_provedeniya)
                         .ToList();
            }
        }

        public List<KURS_Rezultat> GetResults()
        {
            using (var db = GetDb())
            {
                return db.KURS_Rezultat
                         .Include(r => r.KURS_Registratsiya.KURS_Sobaka)
                         .Include(r => r.KURS_Registratsiya.KURS_Vystavka)
                         .Include(r => r.KURS_Registratsiya.KURS_Sobaka.KURS_Vladelec) // <-- ДОБАВЛЕНО
                         .OrderByDescending(r => r.KURS_Registratsiya.KURS_Vystavka.Data_provedeniya)
                         .ToList();
            }
        }

        public Tuple<bool, string> CreateAdoptionRequest(int dogId, int ownerId, string comment)
        {
            using (var db = GetDb())
            {
                var dog = db.KURS_Sobaka.Find(dogId);
                if (dog == null) return Tuple.Create(false, "Собака не найдена.");
                if (dog.Kod_vladeltsa == ownerId) return Tuple.Create(false, "Это уже ваша собака.");

                bool exists = db.KURS_Zayavka_Usynovlenie
                    .Any(z => z.Kod_sobaki == dogId && z.Kod_vladeltsa == ownerId && z.Status == "На рассмотрении");
                if (exists) return Tuple.Create(false, "У вас уже есть активная заявка на эту собаку.");

                var req = new KURS_Zayavka_Usynovlenie
                {
                    Kod_sobaki = dogId,
                    Kod_vladeltsa = ownerId,
                    Data_zayavki = DateTime.Now,
                    Status = "На рассмотрении",
                    Kommentariy = comment?.Trim()
                };
                db.KURS_Zayavka_Usynovlenie.Add(req);
                db.SaveChanges();
                return Tuple.Create(true, "Заявка на усыновление подана.");
            }
        }

        public List<KURS_Vladelec> GetOwners()
        {
            using (var db = GetDb())
            {
                return db.KURS_Vladelec.OrderBy(o => o.Familiya).ToList();
            }
        }

        public List<KURS_Poroda> GetBreeds()
        {
            using (var db = GetDb())
            {
                return db.KURS_Poroda.OrderBy(b => b.Nazvanie).ToList();
            }
        }

        public List<KURS_Vystavka> GetExhibitions()
        {
            using (var db = GetDb())
            {
                return db.KURS_Vystavka.OrderBy(e => e.Data_provedeniya).ToList();
            }
        }

        public List<KURS_Polzovatel> GetUsers()
        {
            using (var db = GetDb())
            {
                return db.KURS_Polzovatel
                         .Include(u => u.KURS_Rol)
                         .Include(u => u.KURS_Vladelec)
                         .OrderBy(u => u.Login)
                         .ToList();
            }
        }

        public List<KURS_Sobaka> GetDogs() => GetAllDogs();
    }
}