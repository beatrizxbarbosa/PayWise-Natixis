using PayWise.Server.Models;

public class UserProfileDto
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Nif { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public UserRole UserRole { get; set; }

    public UserStatus UserStatus { get; set; }

}
