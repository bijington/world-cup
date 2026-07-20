using System.Xml.Linq;
using SkiaSharp;
using Svg.Skia;
using WorldCup.Models;

namespace WorldCup.Services;

public class CountryService
{
    public async Task<List<Country>> GetCountriesAsync()
    {
        using var stream = await FileSystem.OpenAppPackageFileAsync("world.svg");
        var countries = Parse(stream);
        
        foreach (var country in countries)
        {
            if (string.IsNullOrEmpty(country.IsoCode))
            {
                System.Diagnostics.Debug.WriteLine($"[DEBUG_LOG] Country {country.Name} missing ISO code, skipping flag load.");
                continue;
            }

            if (!country.IsInWorldCup2026)
            {
                continue;
            }

            try
            {
                string flagFileName = $"{country.IsoCode.ToLower()}.svg";
                using var flagStream = await FileSystem.OpenAppPackageFileAsync(flagFileName);

                using var svg = new SKSvg();
                if (svg.Load(flagStream) != null)
                {
                    country.Flag = SKBitmap.FromImage(SKImage.FromPicture(svg.Picture, svg.Picture.CullRect.Size.ToSizeI()));
                    System.Diagnostics.Debug.WriteLine($"[DEBUG_LOG] Loaded flag for {country.IsoCode} ({country.Name})");
                }
            }
            catch (FileNotFoundException)
            {
                // Ignore missing flags
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading flag for {country.IsoCode}: {ex.Message}");
            }
        }

        return countries;
    }

    private static List<Country> Parse(Stream svgStream)
    {
        var countries = new Dictionary<string, Country>();
        var doc = XDocument.Load(svgStream);

        if (doc.Root is null)
        {
            return [];
        }
        
        XNamespace ns = doc.Root.GetDefaultNamespace();

        var paths = doc.Descendants(ns + "path");

        foreach (var path in paths)
        {
            string id = path.Attribute("id")?.Value ?? string.Empty;
            string name = path.Attribute("name")?.Value ?? string.Empty;
            string className = path.Attribute("class")?.Value ?? string.Empty;
            string pathData = path.Attribute("d")?.Value ?? string.Empty;

            if (string.IsNullOrEmpty(pathData)) continue;

            // Priority for country identification:
            // 1. If id is present, it's likely the ISO code.
            // 2. If name is present, it's the country name.
            // 3. If class is present, it's used as the country name (and maybe we can derive ISO or just use it as key).

            string countryName = !string.IsNullOrEmpty(name) ? name : className;
            string isoCode = id ?? string.Empty;

            if (string.IsNullOrEmpty(countryName)) continue;

            if (!countries.TryGetValue(countryName, out var country))
            {
                country = new Country
                {
                    Name = countryName,
                    IsoCode = isoCode
                };
                countries[countryName] = country;
            }

            // Update ISO code if it was missing and we found it now
            if (string.IsNullOrEmpty(country.IsoCode) && !string.IsNullOrEmpty(isoCode))
            {
                country.IsoCode = isoCode;
            }
            
            if (string.IsNullOrEmpty(country.IsoCode) && Country.WorldCup2026Iso2.TryGetValue(countryName, out var isoCodeFromTeam))
            {
                country.IsoCode = isoCodeFromTeam;
            }

            country.Paths.Add(pathData);
        }

        return countries.Values.ToList();
    }
}