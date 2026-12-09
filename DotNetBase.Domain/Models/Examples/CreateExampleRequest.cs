namespace DotNetBase.Domain.Models.Examples
{
    public class CreateExampleRequest
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
