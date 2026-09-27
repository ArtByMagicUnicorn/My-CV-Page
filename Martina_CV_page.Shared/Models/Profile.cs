namespace Ana_CV_page.Models;

public class Profile
{

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public string ProfessionalTitle { get; set; } = string.Empty;

    public string SummaryEnglish { get; set; } = string.Empty;
    public string SummarySwedish { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? LinkedInUrl { get; set; }

    public bool OpenToWork { get; set; }

    public string? PreferredWorkMode { get; set; }
}