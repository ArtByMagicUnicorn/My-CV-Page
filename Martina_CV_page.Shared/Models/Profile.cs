namespace Ana_CV_page.Models;

public class Profile
{

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public LocalizedText ProfessionalTitle { get; set; } = new();

    public LocalizedText Summary { get; set; } = new();

    public LocalizedText Location { get; set; } = new();

    public string Email { get; set; } = string.Empty;

    public string? LinkedInUrl { get; set; }

    public bool OpenToWork { get; set; }

    public LocalizedText PreferredWorkMode { get; set; } = new();
}