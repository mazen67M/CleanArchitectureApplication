using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Application.Commands;
using WebAPI.Application.Queries;
using WebAPI.Core.Entities;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class employeesController(IMediator mediator) : ControllerBase
    {

        [HttpPost]
        public async Task<IActionResult> AddEmployeeAsync([FromBody] EmployeeEntity employee)
        {
            var result = await mediator.Send(new AddEmployeeCommand(employee));

            return Ok(result);
        }

        [HttpGet("Employee")]
        public async Task<IActionResult> GetAllEmployeesAsync()
        {
            var result = await mediator.Send(new GetAllEmployeesQuery());

            return Ok(result);
        }

        [HttpGet("Employee/{id}")]
        public async Task<IActionResult> GetEmployeeById(Guid id)
        {
            var result = await mediator.Send(new GetEmployeeByIdQuery(id));

            return Ok(result);
        }

        [HttpPut("Employee/{id}")]
        public async Task<IActionResult> EditEmployee(Guid id, [FromBody] EmployeeEntity employeeEntity)
        {
            var result = await mediator.Send(new EditEmployeeCommand(id,employeeEntity));

            return Ok(result);
        }
        [HttpDelete("Employee/{id}")]
        public async Task<IActionResult> DeleteEmployee(Guid id )
        {
            var result = await mediator.Send(new DeleteEmployeeCommand(id));

            return Ok(result);
        }
    }
}
