namespace Ana_CV_page.Models;

public class Project
{
    public string Title { get; set; } = string.Empty;
    public LocalizedText Description { get; set; } = new();
    public LocalizedText Contribution { get; set; } = new();

    public List<string> Technologies { get; set; } = [];

    public string? GitHubUrl { get; set; }
    public string? LiveUrl { get; set; }
    public string? ImageUrl { get; set; }

    public int SortOrder { get; set; }
}
