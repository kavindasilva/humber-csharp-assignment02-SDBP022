using EmployeeManager.Application.Repositories;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;

// @TODO: Make comments corrected
namespace EmployeeManager.API.Controllers
{
    [Route("api/assignment")]
    [ApiController]
    public class EmployeeDepartmentAssignmentController
    {
        private readonly ILogger<EmployeeController> _logger;
    }
}
