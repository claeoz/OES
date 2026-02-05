using DataAccessLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLibrary.DataAccess;

public class OESContext: DbContext
{
    public OESContext(DbContextOptions<OESContext> options)
        : base(options)
    {
        
    }
    public DbSet<Product> Products { get; set; }
    public DbSet<Location> Locations { get; set; }
}