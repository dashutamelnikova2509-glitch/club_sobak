namespace ClubAPI.Models
{
    public class Vystavka
    {
        public int Kod_vystavki { get; set; }
        public string Naimenovanie { get; set; }
        public DateTime Data_provedeniya { get; set; }
        public string? Mesto_provedeniya { get; set; } 
    }
}