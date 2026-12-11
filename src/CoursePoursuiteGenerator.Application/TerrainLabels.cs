using CoursePoursuiteGenerator.Domain;

namespace CoursePoursuiteGenerator.Application;

/// <summary>Un même milieu porte un nom différent selon l'univers.</summary>
public static class TerrainLabels
{
    public static string Get(Setting setting, Terrain terrain)
    {
        var scienceFiction = setting == Setting.ScienceFiction;
        return terrain switch
        {
            Terrain.Alleys => scienceFiction ? "Bas-fonds et coursives urbaines" : "Ruelles et toits",
            Terrain.Marketplace => scienceFiction ? "Bazar et zone commerciale" : "Place du marché",
            Terrain.Docks => scienceFiction ? "Spatioport et docks" : "Zone portuaire",
            Terrain.UpperCity => scienceFiction ? "Spires et quartiers corporatistes" : "Haute ville",
            Terrain.Countryside => scienceFiction ? "Colonie et terres sauvages" : "Campagne",
            Terrain.Forest => scienceFiction ? "Jungle extraterrestre" : "Forêt",
            Terrain.Mountains => scienceFiction ? "Désert rocheux et canyons" : "Montagne",
            Terrain.Caves => scienceFiction ? "Mines et tunnels d'astéroïde" : "Grottes et tunnels",
            Terrain.Sewers => scienceFiction ? "Conduits et recyclage" : "Égouts",
            Terrain.Stronghold => scienceFiction ? "Vaisseau et station spatiale" : "Château et forteresse",
            _ => throw new ArgumentOutOfRangeException(nameof(terrain))
        };
    }
}
