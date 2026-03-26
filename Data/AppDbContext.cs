using Microsoft.EntityFrameworkCore;
using TaskTrackerApi.Models;

namespace TaskTrackerApi.Data;

// : DbContext means that our class inherits from the DbContext class (important class in EF Core)
public class AppDbContext : DbContext
{

    // Constructor: ASP.NET will create this class automatically using depency injection
    // options contains informations about which database to use, connection string, and EF settings
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    //Creates our table of TaskItems, Tasks
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

}