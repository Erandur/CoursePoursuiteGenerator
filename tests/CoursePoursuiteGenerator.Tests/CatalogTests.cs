using CoursePoursuiteGenerator.Application;
using CoursePoursuiteGenerator.Domain;

namespace CoursePoursuiteGenerator.Tests;

public class CatalogTests
{
    private static ObstacleCatalog Load() => ObstacleCatalog.Load(Path.Combine(AppContext.BaseDirectory, "Data"));

    [Theory]
    [InlineData(Setting.MedievalFantasy)]
    [InlineData(Setting.ScienceFiction)]
    public void EveryTerrain_HasTwentyDistinctObstacles(Setting setting)
    {
        var obstacles = Load().Get(setting);

        foreach (var terrain in Enum.GetValues<Terrain>())
        {
            Assert.Equal(20, obstacles.Where(o => o.Terrain == terrain).Select(o => o.Title).Distinct().Count());
        }

        Assert.Equal(obstacles.Count, obstacles.Select(o => o.Title).Distinct().Count());
    }

    [Fact]
    public void Generate_ReturnsTenDistinctObstaclesSharedBetweenTerrains()
    {
        var service = Service(TempFile());

        var table = service.Generate(Setting.MedievalFantasy, [Terrain.Docks, Terrain.Sewers]);

        Assert.Equal(10, table.Select(o => o.Title).Distinct().Count());
        Assert.Equal(5, table.Count(o => o.Terrain == Terrain.Docks));
        Assert.Equal(5, table.Count(o => o.Terrain == Terrain.Sewers));
    }

    private static string TempFile() => Path.Combine(Path.GetTempPath(), $"historique-{Guid.NewGuid():N}.txt");

    private static ChaseService Service(string historyPath) =>
        new(Load(), new ObstaclePicker(new Random(1)), new ObstacleHistory(historyPath));

    [Fact]
    public void PlayedObstacles_AreDrawnLast_EvenAfterARestart()
    {
        var path = TempFile();
        try
        {
            var first = Service(path).Generate(Setting.MedievalFantasy, [Terrain.Docks]);
            Assert.True(Service(path).MarkPlayed(Setting.MedievalFantasy, first));

            var second = Service(path).Generate(Setting.MedievalFantasy, [Terrain.Docks]);

            Assert.Empty(first.Select(o => o.Title).Intersect(second.Select(o => o.Title)));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Replacement_PrefersAnObstacleNeverPlayed()
    {
        var path = TempFile();
        try
        {
            var all = new ObstacleHistory(path);
            var docks = Load().Get(Setting.MedievalFantasy).Where(o => o.Terrain == Terrain.Docks).ToList();
            all.Add(Setting.MedievalFantasy, docks.Skip(1).Select(o => o.Title));

            var replacement = Service(path).PickReplacement(Setting.MedievalFantasy, [Terrain.Docks], []);

            Assert.Equal(docks[0].Title, replacement!.Title);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Parse_ReportsTheFaultyLine()
    {
        var error = Assert.Throws<FormatException>(
            () => ObstacleCatalog.Parse(["[port]", "Obstacle | Test | 1 | inconnu"], "test.txt"));

        Assert.Contains("ligne 2", error.Message);
    }
}
