//using EmployeeManager.Application.Repositories;
//using System;
//using System.Collections.Generic;
//using System.Text;
using EmployeeManager.Application.Repositories;
using EmployeeManager.Core.Models;

namespace EmployeeManager.Infrastructure
{
    public class EmployeeDepartmentAssignmentRepository : IEmployeeDepartmentAssignmentRepository
    {
        protected readonly AppDbContext _context;

        public EmployeeDepartmentAssignmentRepository(AppDbContext context)
        {
            _context = context;
        }

        Task<Employee> IEmployeeDepartmentAssignmentRepository.CreateEmployeeDepartmentAssignment(EmployeeDepartmentAssignment employeeDepartmentAssignment, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        Task<bool> IEmployeeDepartmentAssignmentRepository.DeleteEmployeeDepartmentAssignmentRepository(int id, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        Task<EmployeeDepartmentAssignment?> IEmployeeDepartmentAssignmentRepository.GetEmployeeDepartmentAssignmentById(int id, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        Task<EmployeeDepartmentAssignment?> IEmployeeDepartmentAssignmentRepository.UpdateEmployeeDepartmentAssignmentRepository(int id, EmployeeDepartmentAssignment employeeDepartmentAssignment, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
