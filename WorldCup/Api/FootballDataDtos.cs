using System.Text.Json.Serialization;

namespace WorldCup.Api
{
    public class Area
    {
        [JsonPropertyName("id")] public long? Id { get; set; }
        [JsonPropertyName("name")] public string Name { get; set; }
        [JsonPropertyName("code")] public string Code { get; set; }
        [JsonPropertyName("flag")] public string Flag { get; set; }
    }

    public class Competition
    {
        [JsonPropertyName("id")] public long? Id { get; set; }
        [JsonPropertyName("area")] public Area Area { get; set; }
        [JsonPropertyName("name")] public string Name { get; set; }
        [JsonPropertyName("code")] public string Code { get; set; }
        [JsonPropertyName("type")] public string Type { get; set; }
        [JsonPropertyName("emblem")] public string Emblem { get; set; }
        [JsonPropertyName("plan")] public string Plan { get; set; }
        [JsonPropertyName("currentSeason")] public Season CurrentSeason { get; set; }
        [JsonPropertyName("numberOfAvailableSeasons")] public int NumberOfAvailableSeasons { get; set; }
        [JsonPropertyName("lastUpdated")] public DateTime LastUpdated { get; set; }
    }

    public class Season
    {
        [JsonPropertyName("id")] public long? Id { get; set; }
        [JsonPropertyName("startDate")] public string StartDate { get; set; }
        [JsonPropertyName("endDate")] public string EndDate { get; set; }
        [JsonPropertyName("currentMatchday")] public int? CurrentMatchday { get; set; }
        [JsonPropertyName("winner")] public Team Winner { get; set; }
    }

    public class Team
    {
        [JsonPropertyName("id")] public long? Id { get; set; }
        [JsonPropertyName("name")] public string Name { get; set; }
        [JsonPropertyName("shortName")] public string ShortName { get; set; }
        [JsonPropertyName("tla")] public string Tla { get; set; }
        [JsonPropertyName("crest")] public string Crest { get; set; }
        [JsonPropertyName("address")] public string Address { get; set; }
        [JsonPropertyName("website")] public string Website { get; set; }
        [JsonPropertyName("founded")] public int? Founded { get; set; }
        [JsonPropertyName("clubColors")] public string ClubColors { get; set; }
        [JsonPropertyName("venue")] public string Venue { get; set; }
        [JsonPropertyName("lastUpdated")] public DateTime LastUpdated { get; set; }
    }

    public class Match
    {
        [JsonPropertyName("id")] public long? Id { get; set; }
        [JsonPropertyName("competition")] public Competition Competition { get; set; }
        [JsonPropertyName("season")] public Season Season { get; set; }
        [JsonPropertyName("utcDate")] public DateTime UtcDate { get; set; }
        [JsonPropertyName("status")] public string Status { get; set; }
        [JsonPropertyName("matchday")] public int? Matchday { get; set; }
        [JsonPropertyName("stage")] public string Stage { get; set; }
        [JsonPropertyName("group")] public string Group { get; set; }
        [JsonPropertyName("lastUpdated")] public DateTime LastUpdated { get; set; }
        [JsonPropertyName("homeTeam")] public Team HomeTeam { get; set; }
        [JsonPropertyName("awayTeam")] public Team AwayTeam { get; set; }
        [JsonPropertyName("score")] public Score Score { get; set; }
    }

    public class Score
    {
        [JsonPropertyName("winner")] public string Winner { get; set; }
        [JsonPropertyName("duration")] public string Duration { get; set; }
        [JsonPropertyName("fullTime")] public TimeScore FullTime { get; set; }
        [JsonPropertyName("halfTime")] public TimeScore HalfTime { get; set; }
    }

    public class TimeScore
    {
        [JsonPropertyName("home")] public int? Home { get; set; }
        [JsonPropertyName("away")] public int? Away { get; set; }
    }

    public class CompetitionMatchesResponse
    {
        [JsonPropertyName("count")] public int Count { get; set; }
        [JsonPropertyName("competition")] public Competition Competition { get; set; }
        [JsonPropertyName("matches")] public List<Match> Matches { get; set; }
    }

    public class StandingsResponse
    {
        [JsonPropertyName("competition")] public Competition Competition { get; set; }
        [JsonPropertyName("season")] public Season Season { get; set; }
        [JsonPropertyName("standings")] public List<Standing> Standings { get; set; }
    }

    public class Standing
    {
        [JsonPropertyName("stage")] public string Stage { get; set; }
        [JsonPropertyName("type")] public string Type { get; set; }
        [JsonPropertyName("group")] public string Group { get; set; }
        [JsonPropertyName("table")] public List<TableEntry>? Table { get; set; }
    }

    public class TableEntry
    {
        [JsonPropertyName("position")] public int Position { get; set; }
        [JsonPropertyName("team")] public Team Team { get; set; }
        [JsonPropertyName("playedGames")] public int PlayedGames { get; set; }
        [JsonPropertyName("form")] public string Form { get; set; }
        [JsonPropertyName("won")] public int Won { get; set; }
        [JsonPropertyName("draw")] public int Draw { get; set; }
        [JsonPropertyName("lost")] public int Lost { get; set; }
        [JsonPropertyName("points")] public int Points { get; set; }
        [JsonPropertyName("goalsFor")] public int GoalsFor { get; set; }
        [JsonPropertyName("goalsAgainst")] public int GoalsAgainst { get; set; }
        [JsonPropertyName("goalDifference")] public int GoalDifference { get; set; }
    }
}
