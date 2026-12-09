using DotNetBase.Domain.Common;

namespace DotNetBase.Domain.Entities
{
    // Placeholder entity: rename or copy it for your own domain.
    public class Example : BaseEntity
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
