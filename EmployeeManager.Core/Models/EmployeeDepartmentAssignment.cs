
namespace EmployeeManager.Core.Models;

public class EmployeeDepartmentAssignment
{
    public int AssignmentId { get; set; }

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; }

    public int DepartmentId { get; set; }
    public Department Department { get; set; }

    public DateTime AssignmentDate { get; set; }

    public AssignmentStatus Status { get; set; }

}
