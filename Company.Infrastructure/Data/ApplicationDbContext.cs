using Company.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace Company.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Blog> Blogs { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
       base.OnModelCreating(modelBuilder);


       // modelBuilder.Entity<Role>()
          //  .HasData(
              //  new Role { Id = 1, Name = "Admin" },
           //     new Role { Id = 2, Name = "User" },
              //  new Role { Id = 3, Name = "Employee" });


             // modelBuilder.Entity<Employee>()
                //  .HasMany(e => e.Roles)
                 // .WithMany(r=>r.Employees);

        //modelBuilder.Entity<Blog>()
            //.HasOne(b => b.Employee)
            //.WithMany(e=>e.Blogs)
            //.HasForeignKey(b => b.EmployeeId);
    }
}
