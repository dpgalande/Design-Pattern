using CommandDesignPatternWebApiDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace CommandDesignPatternWebApiDemo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Employee> Employees => Set<Employee>();
    }
}
