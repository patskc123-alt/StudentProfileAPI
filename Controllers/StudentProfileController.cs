using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using StudentProfileAPI.Data;
using StudentProfileAPI.Models;
using System.Linq;

namespace StudentProfileAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentProfileController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentProfileController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id?}")]
        public async Task<IActionResult> Get(int? id)
        {
            if (id == null || id == 0)
                return Ok(await _context.StudentProfiles.Take(5).ToListAsync());

            var item = await _context.StudentProfiles.FindAsync(id);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create(StudentProfile profile)
        {
            _context.StudentProfiles.Add(profile);
            await _context.SaveChangesAsync();
            return Ok(profile);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, StudentProfile updated)
        {
            if (id != updated.Id) return BadRequest();

            _context.Entry(updated).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.StudentProfiles.FindAsync(id);
            if (item == null) return NotFound();

            _context.StudentProfiles.Remove(item);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
