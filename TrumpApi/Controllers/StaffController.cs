using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrumpApi.Contexts;
using TrumpApi.Models;

namespace TrumpApi.Controllers;

[ApiController]
[Route("api/[controller]")]

public class StaffController : ControllerBase
{
    private readonly TrumpContext _trumpContext;
    public StaffController(TrumpContext trumpContext)
    {
        _trumpContext = trumpContext;
    }

    [HttpGet]
    public async Task<List<Staff>> Get()
    {
        List<Staff> staffs = await _trumpContext.Staffs.ToListAsync();
        return staffs;
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<Staff?>> Get(int id)
    {
        Staff? searchedStaff = await _trumpContext.Staffs.FindAsync(id);
        if (searchedStaff != null)
        {
            return searchedStaff;
        }
        else
        {
            return NotFound();
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Staff>> Delete(int id)
    {
        Staff? staffToDelete = await _trumpContext.Staffs.FindAsync(id);
        if (staffToDelete != null)
        {
            _trumpContext.Staffs.Remove(staffToDelete);
            await _trumpContext.SaveChangesAsync();
            return staffToDelete;
        }
        else 
        {
            return NotFound();
        
        }
    }
    
    [HttpPost]
    public async Task<ActionResult<Staff>> Post(Staff newStaff)
    {
        _trumpContext.Staffs.Add(newStaff);
        await _trumpContext.SaveChangesAsync();
        return CreatedAtAction("Get", new{id = newStaff.Id}, newStaff);
    }
}