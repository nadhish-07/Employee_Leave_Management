using Microsoft.Data.SqlClient;
using System.Data;
using Employee_Leave_Management.Models;

namespace Employee_Leave_Management.DataAccess
{
    public class LeaveRepository
    {
        private readonly string _connectionString;

        public LeaveRepository(IConfiguration configuration)
        {
            _connectionString = configuration
                .GetConnectionString("DefaultConnection")!;
        }

       
        public void ApplyLeave(LeaveRequest leave)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_ApplyLeave", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeId", leave.EmployeeId);
            cmd.Parameters.AddWithValue("@LeaveType", leave.LeaveType);
            cmd.Parameters.AddWithValue("@FromDate", leave.FromDate);
            cmd.Parameters.AddWithValue("@ToDate", leave.ToDate);
            cmd.Parameters.AddWithValue("@Reason", leave.Reason);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        
        public List<LeaveRequest> GetAllLeaves()
        {
            var list = new List<LeaveRequest>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_GetAllLeaves", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) list.Add(MapLeave(reader));
            return list;
        }

       
        public LeaveRequest? GetLeaveById(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_GetLeaveById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@LeaveId", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapLeave(reader) : null;
        }

        
        public void UpdateLeaveStatus(int id, string status)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_UpdateLeaveStatus", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@LeaveId", id);
            cmd.Parameters.AddWithValue("@Status", status);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        public List<LeaveRequest> GetLeavesByEmployee(int empId)
        {
            var list = new List<LeaveRequest>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_GetLeavesByEmployee", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeId", empId);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) list.Add(MapLeave(reader));
            return list;
        }

        private LeaveRequest MapLeave(SqlDataReader r) => new LeaveRequest
        {
            LeaveId = (int)r["LeaveId"],
            EmployeeId = (int)r["EmployeeId"],
            LeaveType = r["LeaveType"].ToString()!,
            FromDate = (DateTime)r["FromDate"],
            ToDate = (DateTime)r["ToDate"],
            Reason = r["Reason"].ToString()!,
            Status = r["Status"].ToString()!
        };
    }
}