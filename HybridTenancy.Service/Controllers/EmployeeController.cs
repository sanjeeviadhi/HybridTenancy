using HybridTenancy.Application.Models;
using HybridTenancy.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace HybridTenancy.Service.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly ITenantService _tenantService;

        public EmployeeController(IEmployeeService employeeService, ITenantService tenantService)
        {
            _employeeService = employeeService;
            _tenantService = tenantService;
        }

        [HttpPost("{identifier}")]
        public async Task<IActionResult> CreateEmployee(string identifier, [FromBody] EmployeeDto dto)
        {
            var tenant = await _tenantService.GetTenantByIdentifierAsync(identifier);

            if (tenant == null)
                return BadRequest("Invalid tenant.");

            if (tenant.ValidTill < DateTime.UtcNow)
                return BadRequest("Expired tenant.");

            HttpContext.Items["TenantInfo"] = tenant;
            await _employeeService.AddEmployeeAsync(dto);
            return Ok("Employee created");
        }

        [HttpGet("{identifier}")]
        public async Task<IActionResult> GetAllEmployees(string identifier)
        {
            var tenant = await _tenantService.GetTenantByIdentifierAsync(identifier);

            if (tenant == null)
                return BadRequest("Invalid tenant.");

            if (tenant.ValidTill < DateTime.UtcNow)
                return BadRequest("Expired tenant.");

            HttpContext.Items["TenantInfo"] = tenant;
            var employees = await _employeeService.GetAllEmployeesAsync();
            return Ok(employees);
        }

        [HttpGet("{identifier}/{id}")]
        public async Task<IActionResult> GetById(string identifier, Guid id)
        {
            var tenant = await _tenantService.GetTenantByIdentifierAsync(identifier);

            if (tenant == null )
                return BadRequest("Invalid tenant.");

            if(tenant.ValidTill < DateTime.UtcNow)
                return BadRequest("Expired tenant.");

            HttpContext.Items["TenantInfo"] = tenant;
            var employee = await _employeeService.GetEmployeeByIdAsync(id);
            if (employee == null) return NotFound();
            return Ok(employee);
        }

        [HttpPut("{identifier}")]
        public async Task<IActionResult> Update(string identifier, [FromBody] EmployeeDto dto)
        {
            var tenant = await _tenantService.GetTenantByIdentifierAsync(identifier);

            if (tenant == null)
                return BadRequest("Invalid tenant.");

            if(tenant.ValidTill < DateTime.UtcNow)
                return BadRequest("Expired tenant.");

            HttpContext.Items["TenantInfo"] = tenant;
            await _employeeService.UpdateEmployeeAsync(dto);
            return Ok("Employee updated");
        }

        [HttpDelete("{identifier}/{id}")]
        public async Task<IActionResult> Delete(string identifier, Guid id)
        {
            var tenant = await _tenantService.GetTenantByIdentifierAsync(identifier);

            if (tenant == null)
                return BadRequest("Invalid tenant.");

            if (tenant.ValidTill < DateTime.UtcNow)
                return BadRequest("Expired tenant.");

            HttpContext.Items["TenantInfo"] = tenant;
            await _employeeService.DeleteEmployeeAsync(id);
            return Ok("Employee deleted");
        }
    }
}
