using HybridTenancy.Application.Models;
using HybridTenancy.Persistence.Entities;

namespace HybridTenancy.Service.Mappers
{
    public class EmployeeMapper
    {
        public Employee ToEntity(EmployeeDto dto, Guid tenantId) => new()
        {
            Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
            TenantId = tenantId,
            Name = dto.Name,
            Position = dto.Position,
            DateOfJoining = dto.DateOfJoining,
            Salary = dto.Salary
        };

        public EmployeeDto ToDto(Employee entity) => new()
        {
            Id = entity.Id,
            Name = entity.Name,
            Position = entity.Position,
            DateOfJoining = entity.DateOfJoining,
            Salary = entity.Salary
        };
    }
}
