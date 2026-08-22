
using EmployeeManager.Core.Models;

namespace EmployeeManager.Application.Repositories
{
    public interface IEmployeeDepartmentAssignmentRepository
    {
        Task<EmployeeDepartmentAssignment?> GetEmployeeDepartmentAssignmentById(int id, CancellationToken cancellationToken = default);

        Task<Employee> CreateEmployeeDepartmentAssignment(EmployeeDepartmentAssignment employeeDepartmentAssignment, CancellationToken cancellationToken = default);

        Task<EmployeeDepartmentAssignment?> UpdateEmployeeDepartmentAssignmentRepository(int id, EmployeeDepartmentAssignment employeeDepartmentAssignment, CancellationToken cancellationToken = default);

        Task<bool> DeleteEmployeeDepartmentAssignmentRepository(int id, CancellationToken cancellationToken = default);
    }
}
