

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Data;
using EmployeeManagement.DTO;
using EmployeeManagement.Models;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<EmployeeDTO>>>> GetEmployees()
        {
            try
            {
                var employees = await _context.Employees
                    .Select(e => new EmployeeDTO
                    {
                        EmployeeId = e.EmployeeId,
                        EmployeeName = e.EmployeeName,
                        EmailAddress = e.EmailAddress,
                        MobileNumber = e.MobileNumber,
                        
                        Salary = e.Salary,
                        JoiningDate = e.JoiningDate,
                        BirthDate = e.BirthDate,
                        IsActive = e.IsActive
                    })
                    .ToListAsync();

                return Ok(new ApiResponse<List<EmployeeDTO>>
                {
                    Status = true,
                    Message = "Employees retrieved successfully",
                    Data = employees,
                    Error = null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<List<EmployeeDTO>>
                {
                    Status = false,
                    Message = "An unexpected error occurred",
                    Data = null,
                    Error = ex.Message
                });
            }
        }


      
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<EmployeeDTO>>> GetEmployeeById(int id)
        {
            try
            {
                var employee = await _context.Employees
                    .Where(e => e.EmployeeId == id)
                    .Select(e => new EmployeeDTO
                    {
                        EmployeeId = e.EmployeeId,
                        EmployeeName = e.EmployeeName,
                        EmailAddress = e.EmailAddress,
                        MobileNumber = e.MobileNumber,
                        
                        Salary = e.Salary,
                        JoiningDate = e.JoiningDate,
                        BirthDate = e.BirthDate,
                        IsActive = e.IsActive
                    })
                    .FirstOrDefaultAsync();

                if (employee == null)
                {
                    return NotFound(new ApiResponse<EmployeeDTO>
                    {
                        Status = false,
                        Message = "Employee not found",
                        Data = null,
                        Error = "Invalid Employee ID"
                    });
                }

                return Ok(new ApiResponse<EmployeeDTO>
                {
                    Status = true,
                    Message = "Employee retrieved successfully",
                    Data = employee,
                    Error = null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<EmployeeDTO>
                {
                    Status = false,
                    Message = "An unexpected error occurred",
                    Data = null,
                    Error = ex.Message
                });
            }
        }


        [HttpPost]
        public async Task<ActionResult<ApiResponse<EmployeeDTO>>> AddEmployee(
            EmployeeDTO employeeDTO)
        {
            try
            {
                var employee = new Employee
                {
                    EmployeeName = employeeDTO.EmployeeName,
                    EmailAddress = employeeDTO.EmailAddress,
                    MobileNumber = employeeDTO.MobileNumber,
                    Salary = employeeDTO.Salary,
                    JoiningDate = employeeDTO.JoiningDate,
                    BirthDate = employeeDTO.BirthDate,
                    IsActive = employeeDTO.IsActive
                };

                _context.Employees.Add(employee);

                await _context.SaveChangesAsync();

                employeeDTO.EmployeeId = employee.EmployeeId;

                return CreatedAtAction(
                    nameof(GetEmployeeById),
                    new { id = employee.EmployeeId },
                    new ApiResponse<EmployeeDTO>
                    {
                        Status = true,
                        Message = "Employee created successfully",
                        Data = employeeDTO,
                        Error = null
                    });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<EmployeeDTO>
                {
                    Status = false,
                    Message = "An unexpected error occurred",
                    Data = null,
                    Error = ex.Message
                });
            }
        }


        
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<EmployeeDTO>>> UpdateEmployee(
            int id,
            EmployeeDTO employeeDTO)
        {
            try
            {
                var employee = await _context.Employees.FindAsync(id);

                if (employee == null)
                {
                    return NotFound(new ApiResponse<EmployeeDTO>
                    {
                        Status = false,
                        Message = "Employee not found",
                        Data = null,
                        Error = "Invalid Employee ID"
                    });
                }

                employee.EmployeeName = employeeDTO.EmployeeName;
                employee.EmailAddress = employeeDTO.EmailAddress;
                employee.MobileNumber = employeeDTO.MobileNumber;
                employee.Salary = employeeDTO.Salary;
                employee.JoiningDate = employeeDTO.JoiningDate;
                employee.BirthDate = employeeDTO.BirthDate;
                employee.IsActive = employeeDTO.IsActive;

                await _context.SaveChangesAsync();

                employeeDTO.EmployeeId = id;

                return Ok(new ApiResponse<EmployeeDTO>
                {
                    Status = true,
                    Message = "Employee updated successfully",
                    Data = employeeDTO,
                    Error = null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<EmployeeDTO>
                {
                    Status = false,
                    Message = "An unexpected error occurred",
                    Data = null,
                    Error = ex.Message
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteEmployee(int id)
        {
            try
            {
                var employee = await _context.Employees.FindAsync(id);

                if (employee == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Status = false,
                        Message = "Employee not found",
                        Data = null,
                        Error = "Invalid Employee ID"
                    });
                }

                _context.Employees.Remove(employee);

                await _context.SaveChangesAsync();

                return Ok(new ApiResponse<object>
                {
                    Status = true,
                    Message = "Employee deleted successfully",
                    Data = null,
                    Error = null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Status = false,
                    Message = "An unexpected error occurred",
                    Data = null,
                    Error = ex.Message
                });
            }
        }

       
            }

            
        }
    

