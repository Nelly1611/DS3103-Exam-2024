using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrumpApi.Contexts;
using TrumpApi.Models;

namespace TrumpApi.Controllers;

[ApiController]
[Route("api/[controller]")]

public class MerchController : ControllerBase
{
    private readonly TrumpContext _trumpContext;
    public MerchController(TrumpContext trumpContext)
    {
        _trumpContext = trumpContext;
    }

    [HttpGet]
    public async Task<List<Merch>> Get()
    {
        List<Merch> merchendise = await _trumpContext.Merchandise.ToListAsync();
        return merchendise;
    }

    [HttpGet]
    [Route("[action]/{category}")]
    public async Task<List<Merch>> GetByCategory(string category)
    {
        List<Merch> merchendise = await _trumpContext.Merchandise
        .Where( merch => merch.Category != null && merch.Category.ToLower().Contains(category.ToLower())).ToListAsync();
        return merchendise;

    }

    [HttpPut]
    public async Task<IActionResult> Put(Merch updatedStock)
    {
        _trumpContext.Entry(updatedStock).State = EntityState.Modified;
        await _trumpContext.SaveChangesAsync();
        return NoContent();
    }

}