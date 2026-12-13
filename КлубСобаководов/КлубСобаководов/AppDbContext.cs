using ClubAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ClubAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Sobaka> KURS_Sobaka { get; set; }
        public DbSet<Vystavka> KURS_Vystavka { get; set; }
        public DbSet<Registratsiya> KURS_Registratsiya { get; set; }
        public DbSet<Polzovatel> KURS_Polzovatel { get; set; }
        public DbSet<DopuskPorody> KURS_Dopusk_porody { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Sobaka>().ToTable("KURS_Sobaka");
            modelBuilder.Entity<Vystavka>().ToTable("KURS_Vystavka");
            modelBuilder.Entity<Registratsiya>().ToTable("KURS_Registratsiya");
            modelBuilder.Entity<Polzovatel>().ToTable("KURS_Polzovatel");
            modelBuilder.Entity<DopuskPorody>().ToTable("KURS_Dopusk_porody");

            modelBuilder.Entity<Sobaka>().HasKey(s => s.Kod_sobaki);
            modelBuilder.Entity<Vystavka>().HasKey(v => v.Kod_vystavki);
            modelBuilder.Entity<Registratsiya>().HasKey(r => r.Kod_registratsii);
            modelBuilder.Entity<Polzovatel>().HasKey(p => p.Kod_polzovatelya);

            // --- ИСПРАВЛЕНИЕ ДЛЯ СОСТАВНОГО КЛЮЧА ---
            // Указываем, что первичный ключ состоит из двух полей
            modelBuilder.Entity<DopuskPorody>()
                .HasKey(d => new { d.Kod_vystavki, d.Kod_porody });
        }
    }
}