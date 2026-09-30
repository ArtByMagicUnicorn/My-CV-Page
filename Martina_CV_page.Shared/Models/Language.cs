namespace Ana_CV_page.Models;

public class Language
{
    public LocalizedText Name { get; set; } = new();
    public LocalizedText Proficiency { get; set; } = new();

    public int SortOrder { get; set; }
}