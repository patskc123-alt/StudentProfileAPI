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
    public class HobbyController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HobbyController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id?}")]
        public async Task<IActionResult> Get(int? id)
        {
            if (id == null || id == 0)
                return Ok(await _context.Hobbies.Take(5).ToListAsync());

            var item = await _context.Hobbies.FindAsync(id);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Hobby hobby)
        {
            _context.Hobbies.Add(hobby);
            await _context.SaveChangesAsync();
            return Ok(hobby);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Hobby updated)
        {
            if (id != updated.Id) return BadRequest();

            _context.Entry(updated).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Hobbies.FindAsync(id);
            if (item == null) return NotFound();

            _context.Hobbies.Remove(item);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
