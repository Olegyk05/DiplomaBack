using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseWorkBack.Data;
using CourseWorkBack.Models;

namespace CourseWorkBack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PositionCategoriesController : ControllerBase
    {
        private readonly CourseWorkBackContext _context;

        public PositionCategoriesController(CourseWorkBackContext context)
        {
            _context = context;
        }

        // GET: api/PositionCategories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PositionCategory>>> GetPositionCategory()
        {
            return await _context.PositionCategory.ToListAsync();
        }

        // GET: api/PositionCategories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PositionCategory>> GetPositionCategory(int id)
        {
            var positionCategory = await _context.PositionCategory.FindAsync(id);

            if (positionCategory == null)
            {
                return NotFound();
            }

            return positionCategory;
        }

        // PUT: api/PositionCategories/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPositionCategory(int id, PositionCategory positionCategory)
        {
            if (id != positionCategory.Id)
            {
                return BadRequest();
            }

            _context.Entry(positionCategory).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PositionCategoryExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/PositionCategories
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PositionCategory>> PostPositionCategory(PositionCategory positionCategory)
        {
            _context.PositionCategory.Add(positionCategory);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPositionCategory", new { id = positionCategory.Id }, positionCategory);
        }

        // DELETE: api/PositionCategories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePositionCategory(int id)
        {
            var positionCategory = await _context.PositionCategory.FindAsync(id);
            if (positionCategory == null)
            {
                return NotFound();
            }

            _context.PositionCategory.Remove(positionCategory);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PositionCategoryExists(int id)
        {
            return _context.PositionCategory.Any(e => e.Id == id);
        }
    }
}
