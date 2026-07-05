using CRUDOPERATION.Database;
using CRUDOPERATION.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUDOPERATION.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeDbcontext dbcontext;
    public EmployeeController(EmployeeDbcontext employeedbcontext)
     { 
            this.dbcontext = employeedbcontext;
     }
      [HttpGet]
     public async Task<IActionResult> GetEmployee()
     {
           var Employees = await dbcontext.Employees.ToListAsync();   
            return Ok(Employees);
      }

     [HttpPost]
     public async Task<IActionResult> CreateEmployee([FromBody]Employee emp)
        {
            emp.Id = Guid.NewGuid();
            await dbcontext.Employees.AddAsync(emp);
            await dbcontext.SaveChangesAsync();
            return Ok(emp);

        }

        //[HttpPut]
        //[Route("(id:guid)")]
        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateEmployee([FromRoute] Guid id,[FromBody] Employee emp)
        {
            var employee = await dbcontext.Employees.FirstOrDefaultAsync(a=>a.Id == id);
            if (employee !=null)
            {
                employee.Name = emp.Name;
                employee.Mobileno = emp.Mobileno;   
                employee.Emailid = emp.Emailid;
                await dbcontext.SaveChangesAsync();


                return Ok(emp);

            }
            else
            {
                return NotFound("Employee is not Found");
            }

        }

        [HttpDelete("{id}")]
        // [Route("(id : guid)")]

        public async Task<IActionResult> DeleteEmployee([FromRoute] Guid id, [FromBody] Employee emp)
        {
            var employee = await dbcontext.Employees.FirstOrDefaultAsync(a => a.Id == id);
            if (employee != null)
            {
                dbcontext.Employees.Remove(employee);
                await dbcontext.SaveChangesAsync();

                return Ok(employee);

            }
            else
            {
                return NotFound("Employee is not Found");
            }

        }

    }
}
