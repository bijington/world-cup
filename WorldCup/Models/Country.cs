using SkiaSharp;

namespace WorldCup.Models
{
    public class Country
    {
        public string IsoCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public List<string> Paths { get; set; } = [];
        public SKBitmap? Flag { get; set; }
        public bool IsInWorldCup2026 => WorldCup2026Iso2.ContainsKey(Name);
        
        public static Dictionary<string, string> WorldCup2026Iso2 { get; } =
            new()
            {
                ["Algeria"] = "DZ",
                ["Argentina"] = "AR",
                ["Australia"] = "AU",
                ["Austria"] = "AT",
                ["Belgium"] = "BE",
                ["Bosnia and Herzegovina"] = "BA",
                ["Brazil"] = "BR",
                ["Cabo Verde"] = "CV",
                ["Canada"] = "CA",
                ["Colombia"] = "CO",
                ["Croatia"] = "HR",
                ["Curaçao"] = "CW",
                ["Czechia"] = "CZ",
                ["DR Congo"] = "CD",
                ["Ecuador"] = "EC",
                ["Egypt"] = "EG",
                ["England"] = "GB",      // special case
                ["France"] = "FR",
                ["Germany"] = "DE",
                ["Ghana"] = "GH",
                ["Haiti"] = "HT",
                ["Iran"] = "IR",
                ["Iraq"] = "IQ",
                ["Japan"] = "JP",
                ["Jordan"] = "JO",
                ["Mexico"] = "MX",
                ["Morocco"] = "MA",
                ["Netherlands"] = "NL",
                ["New Zealand"] = "NZ",
                ["Norway"] = "NO",
                ["Panama"] = "PA",
                ["Paraguay"] = "PY",
                ["Portugal"] = "PT",
                ["Qatar"] = "QA",
                ["Saudi Arabia"] = "SA",
                ["Scotland"] = "GB",     // special case
                ["Senegal"] = "SN",
                ["South Africa"] = "ZA",
                ["South Korea"] = "KR",
                ["Spain"] = "ES",
                ["Sweden"] = "SE",
                ["Switzerland"] = "CH",
                ["Tunisia"] = "TN",
                ["Turkey"] = "TR",
                ["Türkiye"] = "TR",
                ["United States"] = "US",
                ["USA"] = "US",
                ["Uruguay"] = "UY",
                ["Uzbekistan"] = "UZ"
            };
    }
}
