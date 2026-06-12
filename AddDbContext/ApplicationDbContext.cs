using System.Collections.Generic;
using CRM.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
namespace CRM.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<UserDetail> UserDetails { get; set; }
    public DbSet<Company> Companys { get; set; }
        public DbSet<Employeedetail> Employeedetails { get; set; }
        public DbSet<Todo> Todos { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Letter> Letters { get; set; }
    }
    }
