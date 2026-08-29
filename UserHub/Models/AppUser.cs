namespace UserHub.Models;

public class AppUser
{
    public string ID { get; set; }
    public string Email { get; set; }
    public string DisplayName { get; set; }
    public string UserName { get; set; }
    public string PhoneNumber { get; set; }
    public DateTime BirthDate { get; set; }
    public string Country { get; set; }
    public string Bio { get; set; }
    public string Role { get; set; }
    public DateTime CreatedAt { get; set; }
    public string UserId { get; set; } 
}
