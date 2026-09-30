namespace Ana_CV_page.Models;

public class Experience
{
    public LocalizedText JobTitle { get; set; } = new();
    public string Company { get; set; } = string.Empty;

    public string? Location { get; set; }

    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }

    public bool IsCurrent { get; set; }

    public LocalizedText Description { get; set; } = new();

    public List<Achievement> Achievements { get; set; } = [];

    public int SortOrder { get; set; }

    public List<LocalizedText> Highlights { get; set; } = [];
}