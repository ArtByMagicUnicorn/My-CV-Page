using Ana_CV_page.Models;
namespace Ana_CV_page.Services;

public class LanguageService
{
    public string CurrentLanguage { get; private set; } = "en";

    public event Action? OnLanguageChanged;

    public void SetLanguage(string language)
    {
        if (CurrentLanguage == language)
            return;

        CurrentLanguage = language;
        OnLanguageChanged?.Invoke();
    }

    public string GetText(LocalizedText text)
    {
        return CurrentLanguage == "sv"
            ? text.Swedish
            : text.English;
    }
}