namespace ClubAPI.Models
{
    public class Polzovatel
    {
        public int Kod_polzovatelya { get; set; }
        public string Login { get; set; }
        public string Parol_hash { get; set; }
        public int? Kod_roli { get; set; }
        public int? Kod_vladeltsa { get; set; }
    }
}