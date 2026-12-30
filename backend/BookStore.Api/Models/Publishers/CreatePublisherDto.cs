namespace BookStore.Api.Models.Publishers;

public class CreatePublisherDto
{
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
}
