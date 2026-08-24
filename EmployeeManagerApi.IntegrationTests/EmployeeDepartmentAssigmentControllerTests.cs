using EmployeeManager.Application.Dtos;
using EmployeeManager.Core.Models;
using EmployeeManagerApi.IntegrationTests.Urls;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;

namespace EmployeeManagerApi.IntegrationTests;

[Collection(IntegrationTestCollection.Name)]
public class EmployeeDepartmentAssigmentControllerTests
{
    private readonly HttpClient _client;

    public EmployeeDepartmentAssigmentControllerTests(ApiTestFixture fixture)
    {
        _client = fixture.Client;
    }

    [Fact]
    public async Task BR01_PutEmployeeDepartmentAssigment_WhenEmployeeHasMoreThanOneActiveAssignment_ShouldThrow409Conflict()
    {
        //Arrange
        int assignmentId1, assignmentId2;
        var requestPost = new CreateEmployeeDepartmentAssignmentRequest
        {
            EmployeeId = 1,
            DepartmentId = 7,
            AssignmentDate = DateTime.Now
        };

        var responsePost1 = await _client.PostAsJsonAsync(ApiRoutes.Assignments.Base, requestPost);
        var reponseBody1 = await responsePost1.Content.ReadFromJsonAsync<EmployeeDepartmentAssignmentDto>(ApiTestFixture.JsonOptions);
        assignmentId1 = reponseBody1!.AssignmentId;

        var responsePost2 = await _client.PostAsJsonAsync(ApiRoutes.Assignments.Base, requestPost);
        var reponseBody2 = await responsePost2.Content.ReadFromJsonAsync<EmployeeDepartmentAssignmentDto>(ApiTestFixture.JsonOptions);
        assignmentId2 = reponseBody2!.AssignmentId;

        //Act
        var requestPut = new UpdateEmployeeDepartmentAssignmentRequest
        {
            AssignmentDate = DateTime.Now,
            Status = AssignmentStatus.Active
        };
        var responsePut1 = await _client.PutAsJsonAsync(ApiRoutes.Assignments.ById(assignmentId1), requestPut);
        var responsePut2 = await _client.PutAsJsonAsync(ApiRoutes.Assignments.ById(assignmentId2), requestPut);

        //Assert
        responsePost1.StatusCode.Should().Be(HttpStatusCode.Created);
        responsePost2.StatusCode.Should().Be(HttpStatusCode.Created);

        responsePut1.StatusCode.Should().Be(HttpStatusCode.OK);
        responsePut2.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task BR02_PostEmployeeDepartmentAssigment_WhenAssignmentDateMoreThan31Days_ShouldThrow400BadRequest()
    {
        //Arrange
        int assignmentId;
        var requestPost = new CreateEmployeeDepartmentAssignmentRequest
        {
            EmployeeId = 1,
            DepartmentId = 7,
            AssignmentDate = DateTime.Now
        };
        var requestPut = new UpdateEmployeeDepartmentAssignmentRequest
        {
            AssignmentDate = DateTime.Now.AddDays(32),
            Status = AssignmentStatus.Active
        };

        //Act
        var responsePost = await _client.PostAsJsonAsync(ApiRoutes.Assignments.Base, requestPost);
        var reponseBody = await responsePost.Content.ReadFromJsonAsync<EmployeeDepartmentAssignmentDto>(ApiTestFixture.JsonOptions);
        assignmentId = reponseBody!.AssignmentId;

        var responsePut = await _client.PutAsJsonAsync(ApiRoutes.Assignments.ById(assignmentId), requestPut);

        //Assert
        responsePut.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task BR03_PostEmployeeDepartmentAssigment_WhenNewAssignmentCreated_ShouldHasAssignmentStatusScheduled()
    {
        //Arrange
        var requestPost = new CreateEmployeeDepartmentAssignmentRequest
        {
            EmployeeId = 1,
            DepartmentId = 7,
            AssignmentDate = DateTime.Now,
        };

        //Act
        var responsePost1 = await _client.PostAsJsonAsync(ApiRoutes.Assignments.Base, requestPost);

        var reponseBody = await responsePost1.Content.ReadFromJsonAsync<EmployeeDepartmentAssignmentDto>(ApiTestFixture.JsonOptions);
        reponseBody!.AssignmentId.Should().BePositive();
      
        //Assert
        responsePost1.StatusCode.Should().Be(HttpStatusCode.Created);
        reponseBody!.Status.Should().Be(AssignmentStatus.Scheduled);
    }

    [Fact]
    public async Task BR04_PostEmployeeDepartmentAssigment_WhenNewAssignmentCreated_ShouldHasAssignmentStatusScheduled()
    {
        //Arrange
        var requestPost = new CreateEmployeeDepartmentAssignmentRequest
        {
            EmployeeId = 1,
            DepartmentId = 7,
            AssignmentDate = DateTime.Now,
        };

        //Act
        var responsePost1 = await _client.PostAsJsonAsync(ApiRoutes.Assignments.Base, requestPost);
        responsePost1.StatusCode.Should().Be(HttpStatusCode.Created);

        var reponseBody = await responsePost1.Content.ReadFromJsonAsync<EmployeeDepartmentAssignmentDto>(ApiTestFixture.JsonOptions);

        //Assert
        reponseBody!.Status.Should().Be(AssignmentStatus.Scheduled);
        reponseBody!.AssignmentId.Should().BePositive();
    }

    [Fact]
    public async Task BR05_PostEmployeeDepartmentAssigment_WhenEmployeeAssignedToOwnPermanentDepartment_ShouldThrow400BadRequest()
    {
        //Arrange
        var requestPost = new CreateEmployeeDepartmentAssignmentRequest
        {
            EmployeeId = 1,
            DepartmentId = 1,
            AssignmentDate = DateTime.Now,
        };

        //Act
        var responsePost1 = await _client.PostAsJsonAsync(ApiRoutes.Assignments.Base, requestPost);

        //Assert
        responsePost1.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
