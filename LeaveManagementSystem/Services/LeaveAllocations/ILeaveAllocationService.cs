using LeaveManagementSystem.Controllers;
using LeaveManagementSystem.Models.LeaveAllocations;

namespace LeaveManagementSystem.Services.LeaveAllocations
{
    public interface ILeaveAllocationService
    {
        Task AllocationLeave(string employeeIDd);
        Task<EmployeeAllocationVM> GetEmployeeAllocations(string? id);
        Task<List<EmployeeListVM>> GetEmployees();
    }
}