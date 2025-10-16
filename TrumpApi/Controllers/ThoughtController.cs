using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrumpApi.Contexts;
using TrumpApi.Models;

namespace TrumpApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ThoughtController : ControllerBase
{
    private readonly TrumpContext _trumpContext;
    public ThoughtController(TrumpContext trumpContext)
    {
        _trumpContext = trumpContext;
    }

    [HttpGet]
    public async Task<List<Thought>> Get()
    {
        List<Thought> thoughts = await _trumpContext.Thoughts.ToListAsync();
        return thoughts;
    }

    [HttpPost]
    public async Task<ActionResult<Thought>> Post(Thought newThought)
    {
        _trumpContext.Thoughts.Add(newThought);
        await _trumpContext.SaveChangesAsync();
        return CreatedAtAction("Get", new{id = newThought.Id}, newThought);
    }
}