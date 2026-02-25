using BirdCatalog.Data;
using BirdCatalog.Data.Entities;
using System.Diagnostics;
using System.Text.Json;

namespace BirdCatalog.Data.Services;

public class BirdImportService
{
    public async Task ImportBirdsAsync()
    {

        Debug.WriteLine("IMPORT STARTED");

        using var stream = await FileSystem.OpenAppPackageFileAsync("birds_ro.json");
        Debug.WriteLine("STREAM OK");

        using var reader = new StreamReader(stream);
        var json = await reader.ReadToEndAsync();
        Debug.WriteLine("JSON LENGTH: " + json.Length);

        var birds = JsonSerializer.Deserialize<List<BirdImportModel>>(json);
        Debug.WriteLine("BIRDS COUNT: " + birds.Count);

        Debug.WriteLine("FILE EXISTS: " + FileSystem.AppPackageFileExistsAsync("birds_ro.json"));

        using var db = new BirdDbContext();

        foreach (var b in birds)
        {
            if (!db.Birds.Any(x => x.CommonName == b.CommonName))
            {
                db.Birds.Add(new Bird
                {
                    CommonName = b.CommonName,
                    ScientificName = b.ScientificName,
                    ImageUrl = b.ImageUrl
                });
            }
        }

        await db.SaveChangesAsync();
    }
}

public class BirdImportModel
{
    public string CommonName { get; set; }
    public string ScientificName { get; set; }
    public string ImageUrl { get; set; }
}