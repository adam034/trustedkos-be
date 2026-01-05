namespace UserApi.Models;

public class User
{
    public int Id { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public bool IsActive { get; set; }
    public required string Role { get; set; }
    public required long CreatedAt { get; set; }
    public required long UpdatedAt { get; set; }
    public long? DeletedAt { get; set; }
}