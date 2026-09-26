using Ana_CV_page.Models;
using System.Net.Http.Json;

namespace Ana_CV_page.Services;

public class CvDataService
{
    private readonly HttpClient _http;

    public CvDataService(HttpClient http)
    {
        _http = http;
    }
    private CvData? _cv;
    public CvData GetCv()
    {
        return _cv ??= new CvData
        {
            Profile = new Profile
            {
                FirstName = "Martina",
                LastName = "Halldin",

                ProfessionalTitle =
                "Junior Cloud Developer | .NET | Azure | Docker",

                SummaryEnglish = """
                    Cloud Developer student with a background in Helpdesk coordination,
                    where I developed strong skills in technical problem-solving and
                    team coordination. I enjoy bridging the gap between technology and
                    users and am currently focused on building robust cloud solutions
                    in Azure using .NET and Docker. Through previous positions of trust,
                    I am comfortable taking responsibility and communicating with many
                    different stakeholders.
                    """,

                SummarySwedish = """
                    Cloud Developer-student med bakgrund som samordnare inom Helpdesk,
                    där jag utvecklat en stark förmåga inom teknisk problemlösning och
                    teamkoordinering. Jag trivs i gränslandet mellan teknik och användare
                    och fokuserar nu på att bygga robusta molnlösningar i Azure med .NET
                    och Docker. Genom tidigare förtroendeuppdrag är jag van vid att ta
                    stort ansvar och kommunicera med många olika kontaktytor.
                    """,

                Location = "Göteborg med omnejd",

                Email = "martina.halldin@gmail.com",

                LinkedInUrl =
                    "https://www.linkedin.com/in/martina-halldin-0ab056114/",

                OpenToWork = true,

                PreferredWorkMode =
                    "På plats, hybrid eller distans",

                ProfileImageUrl = "images/martina-halldin.png",
                IntroVideoUrl = null,
            },

            BeyondTheNumbers = new BeyondTheNumbersData
            {
                Text = """
                    Outside of tech, I enjoy training, drawing and painting,
                    spending time with friends, and board games. Creativity has
                    always been an important part of who I am, whether I am solving
                    a technical problem or starting a new project.
                    """,
                IsVisible = true
            },

            Experiences =
            [
                new Experience
{
    JobTitle = "Helpdesk Technician / Coordinator - IT",
    Company = "Mölndals stad",
    Location = "Mölndal",
    WorkMode = "Hybrid",

    StartDate = new DateOnly(2015, 7, 1),
    EndDate = null,
    IsCurrent = true,

    Description =
        "Technical support role with experience in coordination, " +
        "identity and access management, and incident handling.",

    Highlights =
    [
        "Coordinated the daily work of the Helpdesk team during 2024–2025",
        "Prioritized support cases and provided operational support to colleagues",
        "Identity and Access Management",
        "Administration of user permissions and consultant accounts",
        "Troubleshooting and resolution of complex technical incidents",
        "Worked across a broad range of systems and platforms"
    ],

    SortOrder = 1
},

                new Experience
{
    JobTitle = "Switchboard Operator",
    Company = "VGR Regionservice",
    Location = "Göteborg / Kungälv",
    WorkMode = "On-Site",

    StartDate = new DateOnly(2008, 4, 1),
    EndDate = new DateOnly(2015, 6, 30),

    Description =
        "Switchboard operator supporting hospitals and other units " +
        "within Västra Götalandsregionen.",

    Highlights =
    [
        "Answered and routed calls for hospitals and other regional units",
        "Handled medical alarms for Sahlgrenska University Hospital",
        "Administrative work related to staff scheduling"
    ],

    SortOrder = 2
},

                new Experience
{
    JobTitle = "Care Assistant - Home Care",
    Company = "Skövde kommun",
    Location = "Skövde",
    WorkMode = "On-Site",

    StartDate = new DateOnly(2004, 6, 1),
    EndDate = new DateOnly(2007, 12, 31),

    Description =
        "Care assistant within municipal home care services.",

    Highlights =
    [
        "Medication distribution",
        "Supported clients with daily household activities",
        "Assisted with personal care and errands",
        "Supervision and support of care recipients"
    ],

    SortOrder = 3
}

            ],

            Education =
            [
                new Education
                {
                    School = "YH Campus Mölndal/YRGO",
                    Program = "Cloud Developer",
                    StartYear = 2025,
                    EndYear = 2027,
                    SortOrder = 1
                },

                new Education
                {
                    School = "Högskolan i Skövde",
                    Program = "Industriell Ekonomi",
                    StartYear = 2004,
                    EndYear = 2007,
                    SortOrder = 2
                }
            ],

            Skills =
[
    new Skill
    {
        Name = "C#",
        Category = "Development",
        SortOrder = 1
    },
    new Skill
    {
        Name = "ASP.NET",
        Category = "Development",
        SortOrder = 2
    },
    new Skill
    {
        Name = "Blazor",
        Category = "Development",
        SortOrder = 3
    },
    new Skill
    {
        Name = "Astro",
        Category = "Development",
        SortOrder = 4
    },

    new Skill
    {
        Name = "Azure",
        Category = "Cloud & DevOps",
        SortOrder = 1
    },
    new Skill
    {
        Name = "AWS",
        Category = "Cloud & DevOps",
        SortOrder = 2
    },
    new Skill
    {
        Name = "Docker",
        Category = "Cloud & DevOps",
        SortOrder = 3
    },
    new Skill
    {
        Name = "Git",
        Category = "Cloud & DevOps",
        SortOrder = 4
    },

    new Skill
    {
        Name = "Technical Problem Solving",
        Category = "Core Skills",
        SortOrder = 1
    },
    new Skill
    {
        Name = "Team Coordination",
        Category = "Core Skills",
        SortOrder = 2
    },
    new Skill
    {
        Name = "Identity & Access Management",
        Category = "Core Skills",
        SortOrder = 3
    },
    new Skill
    {
        Name = "Incident Management",
        Category = "Core Skills",
        SortOrder = 4
    },
    new Skill
    {
        Name = "Communication",
        Category = "Core Skills",
        SortOrder = 5
    }
],
           

            Languages =
            [
                new Language
                {
                    Name = "Svenska",
                    Proficiency = "Modersmåls- eller tvåspråkig nivå",
                    SortOrder = 1
                },

                new Language
                {
                    Name = "Engelska",
                    Proficiency = "Obegränsat i tal och skrift",
                    SortOrder = 2
                }
            ]
        };
    }
    public async Task<CvData?> GetCvAsync()
    {
        return await _http.GetFromJsonAsync<CvData>("cv.json");
    }

    public async Task SaveCvAsync(CvData cv)
    {
        var response = await _http.PutAsJsonAsync("api/cv", cv);
        response.EnsureSuccessStatusCode();
    }
}


    