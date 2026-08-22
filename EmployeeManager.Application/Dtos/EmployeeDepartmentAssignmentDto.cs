using EmployeeManager.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EmployeeManager.Application.Dtos
{
    public record EmployeeDepartmentAssignmentDto(int AssignmentId, int EmployeeId, int DepartmentId, DateTime AssignmentDate, AssignmentStatus Status);

    public class CreateEmployeeDepartmentAssignmentRequest
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "EmployeeId must be a positive integer.")]
        public int EmployeeId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "DepartmentId must be a positive integer.")]
        public int DepartmentId { get; set; }

        [Required]
        [Timestamp]
        public DateTime AssignmentDate { get; set; }

        [Required]
        [Range(0, 4, ErrorMessage = "Invalid Assignment Status.")]
        public AssignmentStatus Status { get; set; }
    }
}
