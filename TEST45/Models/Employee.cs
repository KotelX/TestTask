using System.ComponentModel.DataAnnotations;

namespace TEST45.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public decimal? Salary { get; set; }
    }
}
