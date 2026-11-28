using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.DTO
{
    public class EmployeeDTO
    {
        public int EmployeeId { get; set; }


        public string EmployeeName { get; set; }



        public string EmailAddress { get; set; }

        public string MobileNumber { get; set; }

        public string EmpolyeeCode { get; set; }


        public decimal Salary { get; set; }

        public DateTime JoiningDate { get; set; }

        public DateTime BirthDate { get; set; }

        public bool IsActive { get; set; }
    }
}
