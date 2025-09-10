using Swashbuckle.AspNetCore.Annotations;
using System.Text.Json.Serialization;

namespace HybridTenancy.Application.Models
{
    public class EmployeeDto
    {
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        [SwaggerSchema(ReadOnly = true)]
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Position { get; set; } = null!;
        public DateTime DateOfJoining { get; set; }
        public decimal Salary { get; set; }
    }
}
