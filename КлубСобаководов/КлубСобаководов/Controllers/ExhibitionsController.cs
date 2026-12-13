using ClubAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ClubAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExhibitionsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ExhibitionsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetExhibitions()
        {
            var exhibitions = await _context.KURS_Vystavka.ToListAsync();
            return Ok(exhibitions);
        }
    }
}