
using EmployeeManager.Core.Models;

namespace EmployeeManager.Application.Repositories
{
    public interface IEmployeeDepartmentAssignmentRepository
    {
        Task<EmployeeDepartmentAssignment?> GetEmployeeDepartmentAssignmentById(int id, CancellationToken cancellationToken = default);

        Task<EmployeeDepartmentAssignment> CreateEmployeeDepartmentAssignment(EmployeeDepartmentAssignment employeeDepartmentAssignment, CancellationToken cancellationToken = default);

        Task<EmployeeDepartmentAssignment?> UpdateEmployeeDepartmentAssignmentRepository(int id, EmployeeDepartmentAssignment employeeDepartmentAssignment, CancellationToken cancellationToken = default);

        Task<EmployeeDepartmentAssignment?> GetActiveEmployeeDepartmentAssignmentByEmployeeIdExists(int employee, CancellationToken cancellationToken = default);

        Task<bool> DeleteEmployeeDepartmentAssignmentIfExists(int id, CancellationToken cancellationToken = default);

        Task<bool> IsDepartmentExists(int departmentId, CancellationToken cancellationToken = default);

        Task<Employee?> GetEmployeeById(int employeeId, CancellationToken cancellationToken = default);
    }
}
