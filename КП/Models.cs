using System;
using System.Collections.Generic;

namespace КП
{
    public class Role
    {
        public int KodRoli { get; set; }
        public string NazvanieRoli { get; set; }

        public ICollection<User> Users { get; set; } = new List<User>();
    }

    public class User
    {
        public int KodPolzovatelya { get; set; }
        public string Login { get; set; }
        public string ParolHash { get; set; }

        public int KodRoli { get; set; }
        public Role Role { get; set; }

        public int? KodVladeltsa { get; set; }
        public Owner Owner { get; set; }
    }

    public class Owner
    {
        public int KodVladeltsa { get; set; }
        public string Familiya { get; set; }
        public string Imya { get; set; }
        public string Otchestvo { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Adres { get; set; }

        public ICollection<Dog> Dogs { get; set; } = new List<Dog>();
    }

    public class Breed
    {
        public int KodPorody { get; set; }
        public string Nazvanie { get; set; }
        public string Opisanie { get; set; }
        public string Standart { get; set; }

        public ICollection<Dog> Dogs { get; set; } = new List<Dog>();
    }

    public class Dog
    {
        public int KodSobaki { get; set; }
        public string Klichka { get; set; }

        public int KodPorody { get; set; }
        public Breed Breed { get; set; }

        public int KodVladeltsa { get; set; }
        public Owner Owner { get; set; }

        public DateTime DataRozhdeniya { get; set; }
        public string Okras { get; set; }
        public string Rodoslovnaya { get; set; }
    }

    public class Exhibition
    {
        public int KodVystavki { get; set; }
        public string Naimenovanie { get; set; }
        public DateTime DataProvedeniya { get; set; }
        public string MestoProvedeniya { get; set; }
    }
}