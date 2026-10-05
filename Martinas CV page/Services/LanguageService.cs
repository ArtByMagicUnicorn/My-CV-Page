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

    public string About =>
    CurrentLanguage == "sv" ? "Om mig" : "About";

    public string Education =>
        CurrentLanguage == "sv" ? "Utbildning" : "Education";

    public string Skills =>
        CurrentLanguage == "sv" ? "Kompetenser" : "Skills";

    public string Projects =>
        CurrentLanguage == "sv" ? "Projekt" : "Projects";

    public string Experience =>
        CurrentLanguage == "sv" ? "Erfarenhet" : "Experience";

    public string BeyondTheClouds =>
        CurrentLanguage == "sv" ? "Bortom molnen" : "Beyond the clouds";

    public string Contact =>
        CurrentLanguage == "sv" ? "Kontakt" : "Contact";

    public string ToggleNavigation =>
        CurrentLanguage == "sv" ? "Öppna/stäng navigering" : "Toggle navigation";

    public string OpenToOpportunities =>
    CurrentLanguage == "sv" ? "Öppen för nya möjligheter" : "Open to opportunities";

    public string ViewExperience =>
        CurrentLanguage == "sv" ? "Se erfarenhet" : "View experience";

    public string Focus =>
        CurrentLanguage == "sv" ? "Fokus" : "Focus";

    public string CloudDevelopment =>
        CurrentLanguage == "sv" ? "Moln × Utveckling" : "Cloud × Development";

    public string Background =>
    CurrentLanguage == "sv" ? "Bakgrund" : "Background";

    public string Communication =>
        CurrentLanguage == "sv" ? "Kommunikation" : "Communication";

    public string Languages =>
        CurrentLanguage == "sv" ? "Språk" : "Languages";

    public string ExpertiseAndSystems =>
    CurrentLanguage == "sv" ? "Kompetens & system" : "Expertise & Systems";

    public string CodingKnowledge =>
        CurrentLanguage == "sv" ? "Kunskap inom utveckling." : "Coding knowledge.";

    public string SystemsMindset =>
        CurrentLanguage == "sv" ? "Systemtänk." : "Systems mindset.";

    public string SkillsIntroduction =>
        CurrentLanguage == "sv"
            ? "En växande verktygslåda inom utveckling, praktisk erfarenhet av molnteknik och mer än ett decennium inom IT-drift — en kombination av kod, systemtänk och praktisk problemlösning."
            : "A growing development toolkit, hands-on cloud experience and more than a decade of IT operations knowledge — combining code, systems thinking and practical problem-solving.";

    public string SelectedWork =>
    CurrentLanguage == "sv" ? "Utvalda projekt" : "Selected work";

    public string MyContribution =>
        CurrentLanguage == "sv" ? "Mitt bidrag" : "My contribution";

    public string ViewLive =>
        CurrentLanguage == "sv" ? "Se live" : "View live";

    public string ViewOnGitHub =>
        CurrentLanguage == "sv" ? "Visa på GitHub" : "View on GitHub";

    public string Present =>
    CurrentLanguage == "sv" ? "Pågående" : "Present";

    public string ShowLess =>
        CurrentLanguage == "sv" ? "Visa mindre" : "Show less";

    public string ShowMore =>
        CurrentLanguage == "sv" ? "Visa mer" : "Show more";

    public string Career =>
    CurrentLanguage == "sv" ? "Karriär" : "Career";

    public string MoreToMeThan =>
    CurrentLanguage == "sv" ? "Jag är mer än bara" : "There's more to me than";

    public string CloudsAndCoding =>
        CurrentLanguage == "sv" ? "moln och kod." : "clouds and coding.";

    public string CreativeSoul =>
        CurrentLanguage == "sv" ? "Kreativ själ" : "Creative soul";

    public string CuriousMind =>
        CurrentLanguage == "sv" ? "Nyfiken av naturen" : "Curious mind";

    public string PeopleMatter =>
        CurrentLanguage == "sv" ? "Människor är betydelsefulla" : "People matter";

    public string AlwaysExploring =>
        CurrentLanguage == "sv" ? "Utforskar världen" : "Always exploring";

    public string PersonalPhoto =>
        CurrentLanguage == "sv" ? "Personligt foto" : "Personal photo";

    public string MartinaOutsideOfWork =>
        CurrentLanguage == "sv" ? "Martina utanför jobbet" : "Martina outside of work";

    public string GetInTouch =>
    CurrentLanguage == "sv" ? "Hör av dig" : "Get in touch";

    public string LetsConnect =>
        CurrentLanguage == "sv" ? "Ta kontakt." : "Let's connect.";

    public string ContactIntroduction =>
        CurrentLanguage == "sv"
            ? "Intresserad av molnutveckling, backend-system och att bygga praktiska lösningar? Hör gärna av dig."
            : "Interested in cloud development, backend systems and building practical solutions? Let's talk.";

    public string EmailMe =>
        CurrentLanguage == "sv" ? "Mejla mig" : "Email me";

    public string BackToTop =>
        CurrentLanguage == "sv" ? "Till toppen" : "Back to top";
}