using LeaveManagementSystem.Models.LeaveTypes;

namespace LeaveManagementSystem.Services.LeaveTypes
{
    public interface ILeaveTypeService
    {
        Task<List<LeaveTypeReadOnlyVM>> GetAll();
        Task<T?> Get<T>(int id) where T : class;
        Task Remove(int id);
        Task Edit(LeaveTypeEditVM model);
        Task Create(LeaveTypeCreateVM model);
        bool LeaveTypeExists(int id);
        Task<bool> CheckIfLeaveTypeNameExists(string name);
        Task<bool> CheckIfLeaveTypeNameExistsForEdit(LeaveTypeEditVM leaveTypeEdit);
    }
}
