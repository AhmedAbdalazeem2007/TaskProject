global using ExapmleProject.Models;
global using Microsoft.EntityFrameworkCore;

namespace ExapmleProject.DBContext;

public class MyDataBase : DbContext
{
    public MyDataBase(DbContextOptions<MyDataBase> options)
: base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(MyDataBase).Assembly);
        base.OnModelCreating(builder);
    }
    public DbSet<Employee> Employees { get; set; }
}