using Microsoft.EntityFrameworkCore;
using Models;
namespace DataAccessLayer;
public class NotificationDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {   
        string cs = "Host=localhost;Port=5432;Database=NotificationDb;Username=postgres;Password=teenu@123";
        optionsBuilder.UseNpgsql(cs);
    }
    
    public DbSet<User>  Users { get; set; }
    public DbSet<Notification> Messages { get; set; }
    
}