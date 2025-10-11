// Controllers/TodoController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkingwithSQLLiteinAsp.NETCoreWebAPI.ApplicationDbContext;
using ASPGame.Components.Pages.EconGame.Data;

namespace  ASPGame.Components.Pages.EconGame.Api;
[ApiController]
[Route("api/[controller]/[Action]")]


public class PlayerController : ControllerBase
{
    private readonly AppDbContext _context;

    public PlayerController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Todo
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Player>>> GetTodoItems()
    {
        return await _context.P.ToListAsync();
    }

    // GET: api/Todo/5
    [HttpGet("{id}")]
    public  async Task<ActionResult<Player>> GetTodoItem(long id)
    {
        var p = await _context.P.FindAsync(id);

        if (p == null)
        {
            return NotFound();
        }

        return p;
    }

    // POST: api/Todo
    [HttpPost]
    public async Task<ActionResult<Player>> PostTodoItem(Player p)
    {
        _context.P.Add(p);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTodoItem), new { id = p.Id }, p);
    }

    // PUT: api/Todo/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTodoItem(long id, Player p)
    {
        if (id != p.Id)
        {
            return BadRequest();
        }

        _context.Entry(p).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TodoItemExists(id))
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

    // DELETE: api/Todo/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTodoItem(long id)
    {
        var p = await _context.P.FindAsync(id);
        if (p == null)
        {
            return NotFound();
        }

        _context.P.Remove(p);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool TodoItemExists(long id)
    {
        return _context.P.Any(e => e.Id == id);
    }
}