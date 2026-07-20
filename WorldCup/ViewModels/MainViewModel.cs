using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using WorldCup.Api;
using WorldCup.Models;
using WorldCup.Services;

namespace WorldCup.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly FootballDataService _footballDataService;
    private readonly CountryService _countryService;
    
    private readonly Dictionary<string, TableEntry> _teamStandings = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, List<Match>> _teamMatches = new(StringComparer.OrdinalIgnoreCase);

    [ObservableProperty]
    private List<Country> _countries =[];

    [ObservableProperty]
    private Country? _selectedCountry;

    public MainViewModel(FootballDataService footballDataService, CountryService countryService)
    {
        _footballDataService = footballDataService;
        _countryService = countryService;

        _ = InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        try
        {
            Countries = await _countryService.GetCountriesAsync();

            var standingsTask = _footballDataService.GetWorldCupStandingsAsync().AsTask();
            var matchesTask = _footballDataService.GetWorldCupMatchesAsync().AsTask();

            await Task.WhenAll(standingsTask, matchesTask);

            var standingsResponse = await standingsTask;
            var matchesResponse = await matchesTask;

            if (standingsResponse?.Standings != null)
            {
                foreach (var standing in standingsResponse.Standings)
                {
                    if (standing.Table == null) continue;
                    foreach (var entry in standing.Table)
                    {
                        if (entry.Team?.Name != null)
                        {
                            _teamStandings[entry.Team.Name] = entry;
                        }
                    }
                }
            }

            if (matchesResponse?.Matches != null)
            {
                foreach (var match in matchesResponse.Matches)
                {
                    if (match.HomeTeam?.Name != null)
                    {
                        if (!_teamMatches.TryGetValue(match.HomeTeam.Name, out var homeMatches))
                        {
                            homeMatches = new List<Match>();
                            _teamMatches[match.HomeTeam.Name] = homeMatches;
                        }
                        homeMatches.Add(match);
                    }

                    if (match.AwayTeam?.Name != null)
                    {
                        if (!_teamMatches.TryGetValue(match.AwayTeam.Name, out var awayMatches))
                        {
                            awayMatches = new List<Match>();
                            _teamMatches[match.AwayTeam.Name] = awayMatches;
                        }
                        awayMatches.Add(match);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error initializing MainViewModel: {ex.Message}");
        }
    }
}
