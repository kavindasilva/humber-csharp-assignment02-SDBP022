using Azure;
using EmployeeManager.Application.Dtos;
using EmployeeManager.Core.Models;
using EmployeeManagerApi.IntegrationTests.Urls;
using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using static EmployeeManagerApi.IntegrationTests.Urls.ApiRoutes;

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
            AssignmentDate = DateTime.Now,
        };

        var responsePost1 = await _client.PostAsJsonAsync(ApiRoutes.Assignments.Base, requestPost);
        //responsePost1.StatusCode.Should().Be(HttpStatusCode.Created);
        var z1 = await responsePost1.Content.ReadFromJsonAsync<EmployeeDepartmentAssignmentDto>();
        
        assignmentId1 = z1!.AssignmentId;

        var responsePost2 = await _client.PostAsJsonAsync(ApiRoutes.Assignments.Base, requestPost);
        responsePost2.StatusCode.Should().Be(HttpStatusCode.Created);
        EmployeeDepartmentAssignmentDto? z2 = await responsePost1.Content.ReadFromJsonAsync<EmployeeDepartmentAssignmentDto>();
        assignmentId2 = z1!.AssignmentId;

        var requestPut = new UpdateEmployeeDepartmentAssignmentRequest
        {
            AssignmentDate = DateTime.Now,
            Status = AssignmentStatus.Active
        };
        var responsePut1 = await _client.PutAsJsonAsync(ApiRoutes.Assignments.ById(assignmentId1), requestPut);
        responsePost1.StatusCode.Should().Be(HttpStatusCode.Created);

        //Act
        var responsePut2 = await _client.PutAsJsonAsync(ApiRoutes.Assignments.ById(assignmentId2), requestPut);

        //Assert
        responsePost2.StatusCode.Should().Be(HttpStatusCode.Conflict);

        //response.StatusCode.Should().Be(HttpStatusCode.OK);

        //var employees = await response.Content.ReadFromJsonAsync<List<EmployeeResponse>>();
        //employees.Should().NotBeNull();
        //employees!.Should().NotBeEmpty();
    }

    [Fact]
    public async Task BR02_PostEmployeeDepartmentAssigment_WhenAssignmentDateMoreThan31Days_ShouldThrow400BadRequest()
    {
        //Arrange
        int assignmentId1, assignmentId2;
        var requestPost = new CreateEmployeeDepartmentAssignmentRequest
        {
            EmployeeId = 1,
            DepartmentId = 7,
            AssignmentDate = DateTime.Now,
        };

        var responsePost1 = await _client.PostAsJsonAsync(ApiRoutes.Assignments.Base, requestPost);
        //responsePost1.StatusCode.Should().Be(HttpStatusCode.Created);
        var z1 = await responsePost1.Content.ReadFromJsonAsync<EmployeeDepartmentAssignmentDto>();

    }

    [Fact]
    public async Task BR03_PostEmployeeDepartmentAssigment_WhenNewAssignmentCreated_ShouldHasAssignmentStatusScheduled()
    {
        //Arrange
        int assignmentId1, assignmentId2;
        var requestPost = new CreateEmployeeDepartmentAssignmentRequest
        {
            EmployeeId = 1,
            DepartmentId = 7,
            AssignmentDate = DateTime.Now,
        };

        var responsePost1 = await _client.PostAsJsonAsync(ApiRoutes.Assignments.Base, requestPost);
        //var responseBody =
        //await responsePost1.Content.ReadAsStringAsync();
        //Console.WriteLine(responseBody);

        var reposnseBody = await responsePost1.Content.ReadFromJsonAsync<EmployeeDepartmentAssignmentDto>(ApiTestFixture.JsonOptions);

    }

    // change
    [Fact]
    public async Task BR04_PostEmployeeDepartmentAssigment_WhenNewAssignmentCreated_ShouldHasAssignmentStatusScheduled()
    {
        var requestPost = new CreateEmployeeDepartmentAssignmentRequest
        {
            EmployeeId = 1,
            DepartmentId = 7,
            AssignmentDate = DateTime.Now,
        };

        var responsePost1 = await _client.PostAsJsonAsync(ApiRoutes.Assignments.Base, requestPost);
        responsePost1.StatusCode.Should().Be(HttpStatusCode.Created);

        var reponseBody = await responsePost1.Content.ReadFromJsonAsync<EmployeeDepartmentAssignmentDto>(ApiTestFixture.JsonOptions);
        reponseBody!.AssignmentId.Should().BePositive();
        reponseBody!.Status.Should().Be(AssignmentStatus.Scheduled);
    }

    [Fact]
    public async Task BR05_PostEmployeeDepartmentAssigment_WhenEmployeeAssignedToOwnPermanentDepartment_ShouldThrow400BadRequest()
    {
        //Arrange
        int assignmentId1, assignmentId2;
        var requestPost = new CreateEmployeeDepartmentAssignmentRequest
        {
            EmployeeId = 1,
            DepartmentId = 7,
            AssignmentDate = DateTime.Now,
        };

        var responsePost1 = await _client.PostAsJsonAsync(ApiRoutes.Assignments.Base, requestPost);
        //responsePost1.StatusCode.Should().Be(HttpStatusCode.Created);
        var z1 = await responsePost1.Content.ReadFromJsonAsync<EmployeeDepartmentAssignmentDto>();

    }
}
