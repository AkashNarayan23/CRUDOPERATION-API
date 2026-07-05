using CRUDOPERATION.Models;
using Microsoft.EntityFrameworkCore;

namespace CRUDOPERATION.Database
{
    public class EmployeeDbcontext : DbContext
    {
        public EmployeeDbcontext(DbContextOptions options) : base(options) {


        }


        public DbSet<Employee> Employees { get; set; }
    }
}
    