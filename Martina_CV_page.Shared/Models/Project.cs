namespace Ana_CV_page.Models;

public class Project
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Contribution { get; set; }

    public List<string> Technologies { get; set; } = [];

    public string? GitHubUrl { get; set; }
    public string? LiveUrl { get; set; }
    public string? ImageUrl { get; set; }

    public int SortOrder { get; set; }
}
