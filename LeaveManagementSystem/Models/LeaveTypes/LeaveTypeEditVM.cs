using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models.LeaveTypes;

public class LeaveTypeEditVM : BaseLeaveType
{
    [Required]
    [Length(4, 150, ErrorMessage = "You have violated the length requirements")]
    public string? Name { get; set; }

    [Required]
    [Range(1, 90)]
    [Display(Name = "Maximum Allocation of Days")]
    public int NumberOfDays { get; set; }
}