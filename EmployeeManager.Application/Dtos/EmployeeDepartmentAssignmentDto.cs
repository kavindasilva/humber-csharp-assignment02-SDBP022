using EmployeeManager.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManager.Application.Dtos
{
    public record EmployeeDepartmentAssignmentDto(int AssignmentId, int EmployeeId, int DepartmentId, DateTime AssignmentDate, AssignmentStatus Status);
}
