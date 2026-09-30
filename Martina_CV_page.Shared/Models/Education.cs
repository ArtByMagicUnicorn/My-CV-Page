namespace Ana_CV_page.Models;

public class Education
{
    public string School { get; set; } = string.Empty;
    public LocalizedText Program { get; set; } = new();

    public int StartYear { get; set; }
    public int EndYear { get; set; }

    public LocalizedText Description { get; set; } = new();

    public int SortOrder { get; set; }
}