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
    public class CategoryLinksController : ControllerBase
    {
        private readonly CourseWorkBackContext _context;

        public CategoryLinksController(CourseWorkBackContext context)
        {
            _context = context;
        }

        // GET: api/CategoryLinks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryLinks>>> GetCategoryLinks()
        {
            return await _context.CategoryLinks.ToListAsync();
        }

        // GET: api/CategoryLinks/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryLinks>> GetCategoryLinks(int id)
        {
            var categoryLinks = await _context.CategoryLinks.FindAsync(id);

            if (categoryLinks == null)
            {
                return NotFound();
            }

            return categoryLinks;
        }

        // PUT: api/CategoryLinks/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategoryLinks(int id, CategoryLinks categoryLinks)
        {
            if (id != categoryLinks.Id)
            {
                return BadRequest();
            }

            _context.Entry(categoryLinks).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoryLinksExists(id))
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

        // POST: api/CategoryLinks
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<CategoryLinks>> PostCategoryLinks(CategoryLinks categoryLinks)
        {
            _context.CategoryLinks.Add(categoryLinks);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCategoryLinks", new { id = categoryLinks.Id }, categoryLinks);
        }

        // DELETE: api/CategoryLinks/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategoryLinks(int id)
        {
            var categoryLinks = await _context.CategoryLinks.FindAsync(id);
            if (categoryLinks == null)
            {
                return NotFound();
            }

            _context.CategoryLinks.Remove(categoryLinks);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CategoryLinksExists(int id)
        {
            return _context.CategoryLinks.Any(e => e.Id == id);
        }
    }
}
