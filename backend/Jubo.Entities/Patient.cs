namespace Jubo.Entities
{
    public record Patient
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
    }
}