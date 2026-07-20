using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;

namespace WorldCup.Api;

public class FootballDataService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://api.football-data.org/v4/";

    private CompetitionMatchesResponse? _cachedMatches;
    private StandingsResponse? _cachedStandings;
    private Competition? _cachedCompetitionInfo;

    public FootballDataService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(BaseUrl);

        var apiKey = configuration["FootballData:ApiKey"];
        _httpClient.DefaultRequestHeaders.Add("X-Auth-Token", apiKey);
    }

    public async ValueTask<CompetitionMatchesResponse> GetWorldCupMatchesAsync()
    {
        if (_cachedMatches is not null)
        {
            return _cachedMatches;
        }

        // WC is the code for FIFA World Cup
        _cachedMatches = await _httpClient.GetFromJsonAsync<CompetitionMatchesResponse>("competitions/WC/matches");
        return _cachedMatches;
    }

    public async ValueTask<StandingsResponse> GetWorldCupStandingsAsync()
    {
        if (_cachedStandings is not null)
        {
            return _cachedStandings;
        }

        try
        {
            _cachedStandings = await _httpClient.GetFromJsonAsync<StandingsResponse>("competitions/WC/standings");
            return _cachedStandings;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async ValueTask<Competition> GetWorldCupInfoAsync()
    {
        if (_cachedCompetitionInfo is not null)
        {
            return _cachedCompetitionInfo;
        }

        _cachedCompetitionInfo = await _httpClient.GetFromJsonAsync<Competition>("competitions/WC");
        return _cachedCompetitionInfo;
    }
}