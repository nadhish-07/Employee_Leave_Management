using Employee_Leave_Management.DataAccess;
using Employee_Leave_Management.Models;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Leave_Management.Controllers
{
    [ApiController]
    [Route("api/leaves")]
    public class LeavesController : ControllerBase
    {
        private readonly LeaveRepository _leaveRepo;
        private readonly EmployeeRepository _empRepo;

        public LeavesController(LeaveRepository leaveRepo,
            EmployeeRepository empRepo)
        {
            _leaveRepo = leaveRepo;
            _empRepo = empRepo;
        }
        [HttpPost]
        public IActionResult ApplyLeave([FromBody] LeaveRequest leave)
        {
            try
            {
                if (leave == null)
                    return BadRequest(new { message = "Leave data is required." });

                
                if (!_empRepo.EmployeeExists(leave.EmployeeId))
                    return BadRequest(new { message = "EmployeeId does not exist." });

                
                if (leave.FromDate > leave.ToDate)
                    return BadRequest(new { message = "FromDate cannot be greater than ToDate." });

                
                if (string.IsNullOrWhiteSpace(leave.Reason))
                    return BadRequest(new { message = "Reason is required." });

                _leaveRepo.ApplyLeave(leave);
                return Ok(new { message = "Leave applied successfully. Status: Pending" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error applying leave.",
                    error = ex.Message
                });
            }
        }       
        [HttpGet]
        public IActionResult GetAllLeaves()
        {
            try
            {
                var leaves = _leaveRepo.GetAllLeaves();
                return Ok(leaves);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error fetching leaves.",
                    error = ex.Message
                });
            }
        }       
        [HttpGet("{id}")]
        public IActionResult GetLeaveById(int id)
        {
            try
            {
                var leave = _leaveRepo.GetLeaveById(id);
                if (leave == null)
                    return NotFound(new { message = "Leave not found." });
                return Ok(leave);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error in fetching leave.",
                    error = ex.Message
                });
            }
        }   
        [HttpPut("{id}/approve")]
        public IActionResult ApproveLeave(int id)
        {
            //checking  the id is created if created means approve the leave
            try
            {
                var leave = _leaveRepo.GetLeaveById(id);
                if (leave == null)
                    return NotFound(new { message = "Leave not found." });

                _leaveRepo.UpdateLeaveStatus(id, "Approved");
                return Ok(new { message = "Leave approved successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error approving leave.",
                    error = ex.Message
                });
            }
        }
        [HttpPut("{id}/reject")]
        public IActionResult RejectLeave(int id)
        {
            //delete the id 
            try
            {
                var leave = _leaveRepo.GetLeaveById(id);
                if (leave == null)
                    return NotFound(new { message = "Leave was not found." });

                _leaveRepo.UpdateLeaveStatus(id, "Rejected");
                return Ok(new { message = "Leave was rejected successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error rejecting the leave.",
                    error = ex.Message
                });
            }
        }
    }
}