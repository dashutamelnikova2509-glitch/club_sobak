using System;

namespace ClubAPI.Models
{
    public class Registratsiya
    {
        public int Kod_registratsii { get; set; }
        public int Kod_sobaki { get; set; }
        public int Kod_vystavki { get; set; }
        public DateTime Data_zayavki { get; set; }
        public string Status { get; set; }
    }
}