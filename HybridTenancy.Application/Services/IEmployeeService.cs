using HybridTenancy.Application.Models;

namespace HybridTenancy.Application.Services
{
    public interface IEmployeeService
    {
        Task AddEmployeeAsync(EmployeeDto dto);
        Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync();
        Task<EmployeeDto?> GetEmployeeByIdAsync(Guid id);
        Task UpdateEmployeeAsync(EmployeeDto dto);
        Task DeleteEmployeeAsync(Guid id);
    }
}
