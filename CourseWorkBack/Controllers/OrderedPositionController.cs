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
    public class OrderedPositionController : ControllerBase
    {
        private readonly CourseWorkBackContext _context;

        public OrderedPositionController(CourseWorkBackContext context)
        {
            _context = context;
        }

        // GET: api/OrderedPosition
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderedPosition>>> GetOrderedPosition()
        {
            return await _context.OrderedPosition.ToListAsync();
        }

        // GET: api/OrderedPosition/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderedPosition>> GetOrderedPosition(int id)
        {
            var orderedPosition = await _context.OrderedPosition.FindAsync(id);

            if (orderedPosition == null)
            {
                return NotFound();
            }

            return orderedPosition;
        }

        // PUT: api/OrderedPosition/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrderedPosition(int id, OrderedPosition orderedPosition)
        {
            if (id != orderedPosition.Id)
            {
                return BadRequest();
            }

            _context.Entry(orderedPosition).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrderedPositionExists(id))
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

        // POST: api/OrderedPosition
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<OrderedPosition>> PostOrderedPosition(OrderedPosition orderedPosition)
        {
            _context.OrderedPosition.Add(orderedPosition);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOrderedPosition", new { id = orderedPosition.Id }, orderedPosition);
        }

        // DELETE: api/OrderedPosition/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderedPosition(int id)
        {
            var orderedPosition = await _context.OrderedPosition.FindAsync(id);
            if (orderedPosition == null)
            {
                return NotFound();
            }

            _context.OrderedPosition.Remove(orderedPosition);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool OrderedPositionExists(int id)
        {
            return _context.OrderedPosition.Any(e => e.Id == id);
        }
    }
}
