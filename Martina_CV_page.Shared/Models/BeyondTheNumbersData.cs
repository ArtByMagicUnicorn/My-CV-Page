namespace Ana_CV_page.Models;

public class BeyondTheNumbersData
{
    public LocalizedText Text { get; set; } = new();
    public string? ImageUrl { get; set; }
    public bool IsVisible { get; set; } = true;
}