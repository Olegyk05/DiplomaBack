using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseWorkBack.Data;
using CourseWorkBack.Models;
using MySqlConnector;
using System.Configuration;
using Microsoft.AspNetCore.Authorization;

namespace CourseWorkBack.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly CourseWorkBackContext _context;
        
        public OrdersController(CourseWorkBackContext context)
        {
            _context = context;
            
        }

        // GET: api/Oders
        //[Authorize(Roles = "Admin,Waiter,HallWorker")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOder()
        {
            return await _context.Order.OrderBy(o=>o.Id).ToListAsync();
        }

        // GET: api/Oders/5
        
        [HttpGet("{id}")]
        
        public async Task<ActionResult<Order>> GetOder(int id)
        {
            var oder = await _context.Order.FindAsync(id);

            if (oder == null)
            {
                return NotFound();
            }

            return oder;
        }

        // PUT: api/Oders/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOder(int id, Order oder)
        {
            if (id != oder.Id)
            {
                return BadRequest();
            }

            _context.Entry(oder).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OderExists(id))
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

        // POST: api/Oders
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Order>> PostOder(Order oder)
        {
            _context.Order.Add(oder);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOder", new { id = oder.Id }, oder);
        }

        // DELETE: api/Oders/5
        //[Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOder(int id)
        {
            //var oder = await _context.Oder.FindAsync(id);
            var oder = await _context.Order.FirstOrDefaultAsync(o => o.Id == id);

            if (oder == null)
            {
                return NotFound();
            }

            _context.Order.Remove(oder);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool OderExists(int id)
        {
            return _context.Order.Any(e => e.Id == id);
        }
    }
}
