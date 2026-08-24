using EmployeeManager.API.Controllers;
using EmployeeManager.Application.Dtos;
using EmployeeManager.Application.Repositories;
using EmployeeManager.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace EmployeeManager.Tests;

public class EmployeeDepartmentAssignmentControllerTests
{
    private readonly Mock<IEmployeeDepartmentAssignmentRepository> _assignmentRepository;
    private readonly EmployeeDepartmentAssignmentController _assignmentController;
    private readonly Mock<ILogger<EmployeeDepartmentAssignmentController>> _loggerMock;

    public EmployeeDepartmentAssignmentControllerTests()
    {
        _assignmentRepository = new Mock<IEmployeeDepartmentAssignmentRepository>();
        _loggerMock = new Mock<ILogger<EmployeeDepartmentAssignmentController>>();
        _assignmentController = new EmployeeDepartmentAssignmentController(_loggerMock.Object, _assignmentRepository.Object);
    }

    private static CreateEmployeeDepartmentAssignmentRequest SampleCreateEmployeeDepartmentAssignment(DateTime assignmentDate, int employeeId = 6, int departmentId = 4) =>
        new() { EmployeeId = employeeId, DepartmentId = departmentId, AssignmentDate = assignmentDate };

    [Fact]
    public async Task PostAssignment_WhenEmployeesNotExists_ShouldReturnStatus400BadRequestWithError()
    {
        //Arrange
        var cancellationToken = CancellationToken.None;
        int employeeId = 6;
        var employee = new Employee();

        _assignmentRepository.Setup(repo => repo.GetEmployeeById(employeeId, cancellationToken))
            .ReturnsAsync(null as Employee);

        //Act
        var result = await _assignmentController.CreateEmployeeDepartmentAssignment(SampleCreateEmployeeDepartmentAssignment(DateTime.Today, employeeId), cancellationToken);

        //Assert
        var result400 = Assert.IsType<BadRequestObjectResult>(result);
        _assignmentRepository.Verify(repo => repo.GetEmployeeById(employeeId, CancellationToken.None), Times.Once);
    }
}
