namespace Ana_CV_page.Models;

public class Skill
{
    public string Name { get; set; } = string.Empty;

    public LocalizedText Category { get; set; } = new();

    public int SortOrder { get; set; }
}