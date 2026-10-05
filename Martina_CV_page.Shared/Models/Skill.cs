namespace Ana_CV_page.Models;

public class Skill
{
    public LocalizedText Name { get; set; } = new();

    public LocalizedText Category { get; set; } = new();

    public int SortOrder { get; set; }
}