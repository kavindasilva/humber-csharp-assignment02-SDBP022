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
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> GetEmployeeDepartmentAssignments(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Unsupported call for Employee Department Assignment");
            return BadRequest();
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

            return Ok(ToResponse(employeeDepartmentAssignment));
        }

        [HttpPost]
        [ProducesResponseType(typeof(EmployeeDepartmentAssignment), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult> CreateEmployeeDepartmentAssignment(
            [FromBody] CreateEmployeeDepartmentAssignmentRequest request,
            CancellationToken cancellationToken)
        {
            Employee? employee = await _employeeDepartmentAssignmentRepository.GetEmployeeById(request.EmployeeId, cancellationToken);
            if (employee is null)
            {
                ModelState.AddModelError(
                    nameof(request.EmployeeId),
                    $"Employee {request.EmployeeId} does not exist.");

                return BadRequest(new ValidationProblemDetails(ModelState)
                {
                    Status = StatusCodes.Status400BadRequest
                });
            }

            if (!await _employeeDepartmentAssignmentRepository.IsDepartmentExists(request.DepartmentId, cancellationToken))
            {
                ModelState.AddModelError(
                    nameof(request.DepartmentId),
                    $"Department {request.DepartmentId} does not exist.");

                return BadRequest(new ValidationProblemDetails(ModelState)
                {
                    Status = StatusCodes.Status400BadRequest
                });
            }

            if (!IsAssignmentDateWithinThreshold(request.AssignmentDate!.Value))
            {
                return CreateBadAssignmentDateBody(nameof(request.AssignmentDate));
            }

            if (request.DepartmentId == employee.DepartmentId)
            {
                ModelState.AddModelError(
                    nameof(request.DepartmentId),
                    $"Employee canot be assigned temporary to their own permanent department, DepartmentId = {request.DepartmentId}.");

                return BadRequest(new ValidationProblemDetails(ModelState)
                {
                    Status = StatusCodes.Status400BadRequest
                });
            }

            var created = await _employeeDepartmentAssignmentRepository.CreateEmployeeDepartmentAssignment(
                new EmployeeDepartmentAssignment
                {
                    EmployeeId = request.EmployeeId,
                    DepartmentId = request.DepartmentId,
                    AssignmentDate = request.AssignmentDate!.Value,
                    Status = AssignmentStatus.Scheduled,
                },
                cancellationToken);

            _logger.LogInformation("Created Employee Department Assignment with id {id}", created.AssignmentId);

            //201 Created, with a Location header pointing at the new resource.
            return CreatedAtAction(nameof(GetEmployeeDepartmentAssignmentsId), new { id = created.AssignmentId }, ToResponse(created));
        }

        [HttpPut]
        [Route("{id:int}")]
        [ProducesResponseType(typeof(EmployeeDepartmentAssignment), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult> UpdateEmployeeDepartmentAssignment(
            int id,
            [FromBody] UpdateEmployeeDepartmentAssignmentRequest request,
            CancellationToken cancellationToken)
        {
            EmployeeDepartmentAssignment? existing = await _employeeDepartmentAssignmentRepository.GetEmployeeDepartmentAssignmentById(id, cancellationToken);
            if (existing is null)
                return NotFound();

            if (!IsAssignmentDateWithinThreshold(request.AssignmentDate!.Value))
            {
                return CreateBadAssignmentDateBody(nameof(request.AssignmentDate));
            }

            if (!IsValidTransition(existing.Status, request.Status!.Value))
            {
                ModelState.AddModelError(
                    nameof(request.Status),
                    $"Cannot transition from {existing.Status} to {request.Status}.");

                return BadRequest(new ValidationProblemDetails(ModelState)
                {
                    Status = StatusCodes.Status400BadRequest
                });
            }

            EmployeeDepartmentAssignment? existingAssignment = await _employeeDepartmentAssignmentRepository.GetActiveEmployeeDepartmentAssignmentByEmployeeIdExists(existing.EmployeeId, cancellationToken);
            if (existingAssignment is not null && request.Status == AssignmentStatus.Active && id != existingAssignment!.AssignmentId)
            {
                return CreateActiveAssignmentExistsBody("Assignment id", existing.DepartmentId);
            }

            var updated = await _employeeDepartmentAssignmentRepository.UpdateEmployeeDepartmentAssignmentRepository(
                id,
                new EmployeeDepartmentAssignment
                {
                    EmployeeId = existing.EmployeeId,
                    DepartmentId = existing.DepartmentId,
                    AssignmentDate = request.AssignmentDate!.Value,
                    Status = request.Status!.Value,
                },
                cancellationToken);

            //Still possible if the row was deleted between the two calls above.
            if (updated is null) return NotFound();

            _logger.LogInformation("Updated Employee Department Assignment with id {id}", id);

            return Ok(ToResponse(updated));
        }

        [HttpDelete]
        [Route("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteEmployeeDepartmentAssignmentById(int id, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Deleting Employee Department Assignment with id {id}", id);

            var isDeleted = await _employeeDepartmentAssignmentRepository.DeleteEmployeeDepartmentAssignmentIfExists(id, cancellationToken);

            if (!isDeleted) return NotFound();
            return NoContent();
        }

        private bool IsValidTransition(AssignmentStatus currentStatus, AssignmentStatus expectedStatus)
        {
            if (currentStatus == expectedStatus)
            {
                return true;
            }
            else if (currentStatus == AssignmentStatus.Scheduled)
            {
                return expectedStatus == AssignmentStatus.Active || expectedStatus == AssignmentStatus.Cancelled;
            }
            else if (currentStatus == AssignmentStatus.Active)
            {
                return expectedStatus == AssignmentStatus.Completed || expectedStatus == AssignmentStatus.Cancelled;
            }

            return false;
        }

        private bool IsAssignmentDateWithinThreshold(DateTime assignmentDate)
        {
            const int THRESHOLD_DAYS = 31;
            int dateDiff = (int)(assignmentDate - DateTime.Today).TotalDays;

            return dateDiff <= THRESHOLD_DAYS;
        }

        private BadRequestObjectResult CreateBadAssignmentDateBody(string key)
        {
            ModelState.AddModelError(
                    key,
                    $"AssignmentDate must not be more than 31 days in the future.");

            return BadRequest(new ValidationProblemDetails(ModelState)
            {
                Status = StatusCodes.Status400BadRequest
            });
        }

        private BadRequestObjectResult CreateActiveAssignmentExistsBody(string key, int departmentId)
        {
            ModelState.AddModelError(
                    key,
                    $"Employee already has Active temporary assignment with DepartmentId = {departmentId}.");

            return BadRequest(new ValidationProblemDetails(ModelState)
            {
                Status = StatusCodes.Status409Conflict
            });
        }

        private static EmployeeDepartmentAssignmentDto ToResponse(EmployeeDepartmentAssignment employeeDepartmentAssignment) =>
            new(employeeDepartmentAssignment.AssignmentId, employeeDepartmentAssignment.EmployeeId, employeeDepartmentAssignment.DepartmentId, employeeDepartmentAssignment.AssignmentDate, employeeDepartmentAssignment.Status);
    }
}
