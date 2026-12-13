using System;

namespace ClubAPI.Models
{
    public class Sobaka
    {
        public int Kod_sobaki { get; set; }
        public string Klichka { get; set; }
        public int Kod_porody { get; set; }
        public int Kod_vladeltsa { get; set; }
        public DateTime Data_rozhdeniya { get; set; }
        public string? Okras { get; set; }
        public string? Rodoslovnaya { get; set; }
        public string? PhotoPath { get; set; }
    }
}