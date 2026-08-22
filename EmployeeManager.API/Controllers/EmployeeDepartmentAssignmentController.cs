using Azure;
using EmployeeManager.Application.Dtos;
using EmployeeManager.Application.Repositories;
using EmployeeManager.Core.Models;
using EmployeeManager.Infrastructure;
using Microsoft.AspNetCore.Mvc;

// @TODO: Make comments corrected
namespace EmployeeManager.API.Controllers
{
    [Route("api/assignment")]
    [ApiController]
    public class EmployeeDepartmentAssignmentController : ControllerBase
    {
        private readonly ILogger<EmployeeDepartmentAssignmentController> _logger;
        private readonly IEmployeeDepartmentAssignmentRepository _employeeDepartmentAssignmentRepository;

        public EmployeeDepartmentAssignmentController(ILogger<EmployeeDepartmentAssignmentController> logger, IEmployeeDepartmentAssignmentRepository employeeDepartmentAssignmentRepository)
        {
            _logger = logger;
            _employeeDepartmentAssignmentRepository = employeeDepartmentAssignmentRepository;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<EmployeeDepartmentAssignment>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetEmployeeDepartmentAssignments(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Unsupported call for Employee Department Assignment");
            return Ok();
        }

        [HttpGet]
        [Route("{id:int}")]
        [ProducesResponseType(typeof(EmployeeDepartmentAssignment), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetEmployeeDepartmentAssignmentsId(int id, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Fetching Employee Department Assignment with id {id}", id);

            var employeeDepartmentAssignment = await _employeeDepartmentAssignmentRepository.GetEmployeeDepartmentAssignmentById(id, cancellationToken);

            if (employeeDepartmentAssignment is null) return NotFound();

            return Ok();
        }

        [HttpPut]
        [Route("{id:int}")]
        [ProducesResponseType(typeof(EmployeeDepartmentAssignment), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> UpdateEmployeeDepartmentAssignment(
            int id,
            [FromBody] UpdateEmployeeRequest request,
            CancellationToken cancellationToken)
        {
            _logger.LogInformation("Updated Employee Department Assignment with id {id}", id);

            return Ok();
        }

        [HttpDelete]
        [Route("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteEmployeeDepartmentAssignmentById(int id, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Deleting Employee Department Assignment with id {id}", id);
            return NoContent();
        }

        private static EmployeeDepartmentAssignmentDto ToResponse(EmployeeDepartmentAssignment employeeDepartmentAssignment) =>
            new(employeeDepartmentAssignment.AssignmentId, employeeDepartmentAssignment.EmployeeId, employeeDepartmentAssignment.DepartmentId, employeeDepartmentAssignment.AssignmentDate, employeeDepartmentAssignment.Status);
    }
}
