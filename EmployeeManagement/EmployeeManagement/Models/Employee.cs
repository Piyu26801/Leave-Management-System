using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace EmployeeManagement.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [MaxLength(100)]
        public string EmployeeName { get; set; }


        [MaxLength(100)]
        public string EmailAddress { get; set; }

        [MaxLength(100)]
        public string MobileNumber { get; set; }

        [MaxLength(100)]
        public string EmpolyeeCode { get; set; }

        
        public decimal Salary { get; set; }

        public DateTime JoiningDate { get; set; }

        public DateTime BirthDate { get; set; }

        public bool IsActive { get; set; }

    }
}
