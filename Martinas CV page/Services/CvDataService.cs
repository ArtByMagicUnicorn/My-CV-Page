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
    
    public async Task<CvData?> GetCvAsync()
    {
        return await _http.GetFromJsonAsync<CvData>("cv.json");
    }
}


    