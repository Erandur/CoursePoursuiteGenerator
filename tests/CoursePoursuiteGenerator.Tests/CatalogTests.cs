using CoursePoursuiteGenerator.Application;
using CoursePoursuiteGenerator.Domain;

namespace CoursePoursuiteGenerator.Tests;

public class CatalogTests
{
    private static ObstacleCatalog Load() => ObstacleCatalog.Load(Path.Combine(AppContext.BaseDirectory, "Data"));

    [Theory]
    [InlineData(Setting.MedievalFantasy)]
    [InlineData(Setting.ScienceFiction)]
    public void EveryTerrain_HasTwelveDistinctObstacles(Setting setting)
    {
        var obstacles = Load().Get(setting);

        foreach (var terrain in Enum.GetValues<Terrain>())
        {
            Assert.Equal(12, obstacles.Where(o => o.Terrain == terrain).Select(o => o.Title).Distinct().Count());
        }

        Assert.Equal(obstacles.Count, obstacles.Select(o => o.Title).Distinct().Count());
    }

    [Fact]
    public void Generate_ReturnsTenDistinctObstaclesSharedBetweenTerrains()
    {
        var service = new ChaseService(Load(), new ObstaclePicker(new Random(1)));

        var table = service.Generate(Setting.MedievalFantasy, [Terrain.Docks, Terrain.Sewers]);

        Assert.Equal(10, table.Select(o => o.Title).Distinct().Count());
        Assert.Equal(5, table.Count(o => o.Terrain == Terrain.Docks));
        Assert.Equal(5, table.Count(o => o.Terrain == Terrain.Sewers));
    }

    [Fact]
    public void Parse_ReportsTheFaultyLine()
    {
        var error = Assert.Throws<FormatException>(
            () => ObstacleCatalog.Parse(["[port]", "Obstacle | Test | 1 | inconnu"], "test.txt"));

        Assert.Contains("ligne 2", error.Message);
    }
}
