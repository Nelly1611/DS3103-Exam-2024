#nullable disable
using Microsoft.EntityFrameworkCore;
using TrumpApi.Models;

namespace TrumpApi.Contexts;
public class TrumpContext : DbContext
{
    public TrumpContext(DbContextOptions<TrumpContext> options)
        :base(options){}
    
    public DbSet<Thought> Thoughts { get; set; }
    public DbSet<Merch> Merchandise { get; set; }
    public DbSet<Staff> Staffs { get; set; }

}
