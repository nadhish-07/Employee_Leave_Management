using Employee_Leave_Management.DataAccess;
using Employee_Leave_Management.Models;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Leave_Management.Controllers
{
    [ApiController]
    [Route("api/employees")]
    public class EmployeesController : ControllerBase
    {
        private readonly EmployeeRepository _repo;

        public EmployeesController(EmployeeRepository repo)
        {
            _repo = repo;
        }
       
        [HttpPost]
        public IActionResult AddEmployee([FromBody] Employee emp)
        {
            //here name should be not null this validation is doing here
            try
            {
                if (emp == null)
                    return BadRequest(new { message = "Employee data is required." });
                if (string.IsNullOrWhiteSpace(emp.EmployeeName))
                    return BadRequest(new { message = "Employee Name is required." });
                //and here employee email should be not null and this validation is happening here
                if (string.IsNullOrWhiteSpace(emp.Email))
                    return BadRequest(new { message = "Email is required." });

                _repo.AddEmployee(emp);
                return Ok(new { message = "Employee added successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while adding the employee",
                    error = ex.Message
                });
            }
        
           }
        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            try
            {
                var employees = _repo.GetAllEmployees();
                return Ok(employees);
            }
            catch(Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error in fetching employee",
                    error = ex.Message
                });
            }
            } 
        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            try
            {
                var employee = _repo.GetEmployeeById(id);
                if (employee == null)
                    return NotFound(new { message = "Employee not found." });
                return Ok(employee);
            }
            catch(Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error fetching employee",
                    error=ex.Message

                });
            }
        }
        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, [FromBody] Employee emp)
        {
            try
            {
                if (emp == null)
                    return BadRequest(new
                    {
                        message = "Employee data is required."
                    });
             //checking if it was already exist or not
                var existing = _repo.GetEmployeeById(id);

                if (existing == null)
                    return NotFound(new
                    {
                        message = "Employee was not found."
                    });
                if (string.IsNullOrWhiteSpace(emp.EmployeeName))
                    return BadRequest(new
                    {
                        message = "Employee Name is required."
                    });

                if (string.IsNullOrWhiteSpace(emp.Email))
                    return BadRequest(new
                    {
                        message = "Email ID is required."
                    });

                _repo.UpdateEmployee(id, emp);

                return Ok(new
                {
                    message = "Employee was updated successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error in updating employee.",
                    error = ex.Message
                });
            }
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            //deleting the employee by employeeid
            try
            {
                var existing = _repo.GetEmployeeById(id);

                if (existing == null)
                    return NotFound(new
                    {
                        message = "Employee not found."
                    });

                _repo.DeleteEmployee(id);

                return Ok(new
                {
                    message = "Employee was deleted successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error deleting employee.",
                    error = ex.Message
                });
            }
        }
        [HttpGet("{id}/leaves")]
        public IActionResult GetLeaveHistory(
            int id,
            [FromServices] LeaveRepository leaveRepo)
        {
            try
            {
                var existing = _repo.GetEmployeeById(id);

                if (existing == null)
                    return NotFound(new
                    {
                        message = "Employee was not found."
                    });

                var leaves = leaveRepo.GetLeavesByEmployee(id);

                return Ok(leaves);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error fetching the leave history.",
                    error = ex.Message
                });
            }
        }
    }
}