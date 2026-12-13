using ClubAPI.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace ClubAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class RegistrationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RegistrationsController(AppDbContext context)
        {
            _context = context;
        }
        public class RegistrationRequest
        {
            public int DogId { get; set; }
            public int ExhibitionId { get; set; }
        }

        [HttpPost]
        [Authorize(Roles = "Owner,Admin")] 
        public async Task<IActionResult> RegisterDog([FromBody] RegistrationRequest dto)
        {
            var exhibition = await _context.KURS_Vystavka.FindAsync(dto.ExhibitionId);
            if (exhibition == null)
                return NotFound(new { error = "Выставка не найдена", code = "EXHIBITION_NOT_FOUND" });

            if (exhibition.Data_provedeniya < DateTime.Now)
                return BadRequest(new { error = "Регистрация закрыта", code = "REGISTRATION_CLOSED" });

            var dog = await _context.KURS_Sobaka.FindAsync(dto.DogId);
            if (dog == null)
                return NotFound(new { error = "Собака не найдена", code = "DOG_NOT_FOUND" });

            bool hasLimits = await _context.KURS_Dopusk_porody.AnyAsync(d => d.Kod_vystavki == dto.ExhibitionId);
            if (hasLimits)
            {
                bool isAllowed = await _context.KURS_Dopusk_porody
                    .AnyAsync(d => d.Kod_vystavki == dto.ExhibitionId && d.Kod_porody == dog.Kod_porody);
                if (!isAllowed)
                    return BadRequest(new { error = "Порода не допущена", code = "BREED_NOT_ALLOWED" });
            }
            bool alreadyRegistered = await _context.KURS_Registratsiya
                .AnyAsync(r => r.Kod_sobaki == dto.DogId && r.Kod_vystavki == dto.ExhibitionId);
            if (alreadyRegistered)
                return Conflict(new { error = "Собака уже зарегистрирована", code = "ALREADY_REGISTERED" });
            var reg = new Models.Registratsiya
            {
                Kod_sobaki = dto.DogId,
                Kod_vystavki = dto.ExhibitionId,
                Data_zayavki = DateTime.Now,
                Status = "Заявка"
            };
            _context.KURS_Registratsiya.Add(reg);
            await _context.SaveChangesAsync();

            return StatusCode(201, new
            {
                message = "Заявка успешно подана!",
                registrationId = reg.Kod_registratsii
            });
        }
    }
}