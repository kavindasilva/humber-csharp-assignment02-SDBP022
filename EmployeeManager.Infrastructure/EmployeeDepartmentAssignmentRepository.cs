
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
            _context.EmployeeDepartmentAssignments.Add(employeeDepartmentAssignment);
            await _context.SaveChangesAsync(cancellationToken);

            // SaveChangesAsync populates the identity value on the tracked instance,
            // so employee.Id is now the database-generated key.
            return employeeDepartmentAssignment;
        }

        public async Task<bool> IsActiveEmployeeDepartmentAssignmentByEmployeeIdExists(int employeeId, CancellationToken cancellationToken = default)
        {
            return await _context.EmployeeDepartmentAssignments
                .AsNoTracking()
                .AnyAsync(e => e.EmployeeId == employeeId && e.Status == AssignmentStatus.Active, cancellationToken);
        }

        public async Task<bool> DeleteEmployeeDepartmentAssignmentIfExists(int id, CancellationToken cancellationToken)
        {
            var requestedEmployeeAssignment = await _context.EmployeeDepartmentAssignments
                .FirstOrDefaultAsync(e => e.AssignmentId == id, cancellationToken);

            if (requestedEmployeeAssignment is null) return false;

            _context.EmployeeDepartmentAssignments.Remove(requestedEmployeeAssignment);
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<EmployeeDepartmentAssignment?> GetEmployeeDepartmentAssignmentById(int id, CancellationToken cancellationToken)
        {
            var assignment = await _context.EmployeeDepartmentAssignments
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.AssignmentId == id, cancellationToken);

            return assignment;
        }

        public async Task<EmployeeDepartmentAssignment?> UpdateEmployeeDepartmentAssignmentRepository(int id, EmployeeDepartmentAssignment employeeDepartmentAssignment, CancellationToken cancellationToken)
        {
            var existing = await _context.EmployeeDepartmentAssignments
            .FirstOrDefaultAsync(e => e.AssignmentId == id, cancellationToken);

            if (existing is null) return null;

            existing.EmployeeId = employeeDepartmentAssignment.EmployeeId;
            existing.DepartmentId = employeeDepartmentAssignment.DepartmentId;
            existing.AssignmentDate = employeeDepartmentAssignment.AssignmentDate;
            existing.Status = employeeDepartmentAssignment.Status;

            await _context.SaveChangesAsync(cancellationToken);

            return existing;
        }

        public async Task<bool> IsDepartmentExists(int departmentId, CancellationToken cancellationToken = default)
        {
            return await _context.Departments
                .AsNoTracking()
                .AnyAsync(d => d.Id == departmentId, cancellationToken);
        }

        public async Task<Employee?> GetEmployeeById(int employeeId, CancellationToken cancellationToken = default)
        {
            return await _context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == employeeId, cancellationToken);
        }

    }
}
