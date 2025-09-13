using Microsoft.EntityFrameworkCore;
using EmployeeManagementMVC.Models;

namespace EmployeeManagementMVC.Data
{
    public class AppDbContextClass : DbContext
    {
        public AppDbContextClass(DbContextOptions<AppDbContextClass> options) : base(options) { }

        public DbSet<EmployeeClass> Employees { get; set; }
    }
}
