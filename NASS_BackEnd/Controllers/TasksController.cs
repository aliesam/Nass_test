using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NASS_BackEnd.Data;
using NASS_BackEnd.Models;

namespace NASS_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class TasksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TasksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Tasks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Task_>>> GetTasks(bool IsComplete)
        {
            string accessToken = await HttpContext.GetTokenAsync("access_token");

            var ress = BAse64_dc.Base64Decode(accessToken);

            Guid guid = Guid.Parse(ress.primarysid);
            var _user = await _context.Users.FindAsync(guid);
            if (_user != null)
            {
                if (_user.Username == "admin")
                {
                    return await _context.Tasks_.Where(a => a.IsComplete == IsComplete).ToListAsync();

                }
                else
                {
                    return await _context.Tasks_.Where(a => a.UserId == guid && a.IsComplete == IsComplete).ToListAsync();
                }
            }
            return Unauthorized();
        }

        // GET: api/Tasks/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Task_>> GetTask(Guid id)
        {
            string accessToken = await HttpContext.GetTokenAsync("access_token");

            var ress = BAse64_dc.Base64Decode(accessToken);

            Guid guid = Guid.Parse(ress.primarysid);
            var _user = await _context.Users.FindAsync(guid);
            if (_user.Username == "admin")
            {

                var task = await _context.Tasks_.FindAsync(id);

                if (task == null)
                {
                    return NotFound();
                }

                return task;

            }
            return Unauthorized();
        }

        // PUT: api/Tasks/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTask(Guid id, Task_ task)
        {

            if (id != task.Id)
            {
                return BadRequest();
            }

            _context.Entry(task).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TaskExists(id))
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

        // POST: api/Tasks
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Task>> PostTask(Task_ task)
        {
            task.IsComplete = false;
            string accessToken = await HttpContext.GetTokenAsync("access_token");

            var ress = BAse64_dc.Base64Decode(accessToken);

            Guid guid = Guid.Parse(ress.primarysid);
            var _user = await _context.Users.FindAsync(guid);
            if (_user != null)
            {
                if (_user.Username == "admin")
                {
                    _context.Tasks_.Add(task);
                    await _context.SaveChangesAsync();

                    return CreatedAtAction("GetTask", new { id = task.Id }, task);
                }
            }
            return Unauthorized();
        }

        // DELETE: api/Tasks/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(Guid id)
        {
            string accessToken = await HttpContext.GetTokenAsync("access_token");
            var ress = BAse64_dc.Base64Decode(accessToken);
            Guid guid = Guid.Parse(ress.primarysid);
            var _user = await _context.Users.FindAsync(guid);
            if (_user != null)
            {
                if (_user.Username == "admin")
                {
                    var task = await _context.Tasks_.FindAsync(id);
                    if (task == null)
                    {
                        return NotFound();
                    }

                    _context.Tasks_.Remove(task);
                    await _context.SaveChangesAsync();

                    return NoContent();
                }
            }
            return Unauthorized();
        }

        private bool TaskExists(Guid id)
        {
            return _context.Tasks_.Any(e => e.Id == id);
        }
    }
}
