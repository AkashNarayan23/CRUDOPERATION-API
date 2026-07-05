using System.ComponentModel.DataAnnotations;

namespace CRUDOPERATION.Models
{
    public class Employee
    {
        [Key]   
        public Guid Id { get; set; } 
        public string Name { get; set; }
        public string Mobileno { get; set; }
        public string Emailid { get; set; }
    }
}
