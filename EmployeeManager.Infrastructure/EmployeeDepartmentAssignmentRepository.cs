
using EmployeeManager.Application.Repositories;
using EmployeeManager.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManager.Infrastructure
{
    public class EmployeeDepartmentAssignmentRepository : IEmployeeDepartmentAssignmentRepository
    {
        protected readonly AppDbContext _context;

        public EmployeeDepartmentAssignmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<EmployeeDepartmentAssignment> CreateEmployeeDepartmentAssignment(EmployeeDepartmentAssignment employeeDepartmentAssignment, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteEmployeeDepartmentAssignmentRepository(int id, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public async Task<EmployeeDepartmentAssignment?> GetEmployeeDepartmentAssignmentById(int id, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public async Task<EmployeeDepartmentAssignment?> UpdateEmployeeDepartmentAssignmentRepository(int id, EmployeeDepartmentAssignment employeeDepartmentAssignment, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> IsDepartmentExists(int departmentId, CancellationToken cancellationToken = default)
        {
            return await _context.Departments
                .AsNoTracking()
                .AnyAsync(d => d.Id == departmentId, cancellationToken);
        }

        public async Task<bool> IsEmployeeExists(int employeeId, CancellationToken cancellationToken = default)
        {
            return await _context.Employees
                .AsNoTracking()
                .AnyAsync(e => e.Id == employeeId, cancellationToken);
        }

    }
}
