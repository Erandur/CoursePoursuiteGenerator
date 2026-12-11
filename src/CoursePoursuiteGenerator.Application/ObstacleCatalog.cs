using CoursePoursuiteGenerator.Domain;

namespace CoursePoursuiteGenerator.Application;

/// <summary>
/// Lit les tables d'obstacles depuis des fichiers texte modifiables à la main :
/// une section [milieu], puis une ligne "Obstacle | Test | gain | échec" par obstacle.
/// </summary>
public sealed class ObstacleCatalog
{
    private static readonly Dictionary<string, Terrain> Sections = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ruelles"] = Terrain.Alleys,
        ["marche"] = Terrain.Marketplace,
        ["port"] = Terrain.Docks,
        ["haute-ville"] = Terrain.UpperCity,
        ["campagne"] = Terrain.Countryside,
        ["foret"] = Terrain.Forest,
        ["montagne"] = Terrain.Mountains,
        ["grottes"] = Terrain.Caves,
        ["egouts"] = Terrain.Sewers,
        ["forteresse"] = Terrain.Stronghold
    };

    private readonly Dictionary<Setting, IReadOnlyList<Obstacle>> _obstacles;

    private ObstacleCatalog(Dictionary<Setting, IReadOnlyList<Obstacle>> obstacles) => _obstacles = obstacles;

    public static ObstacleCatalog Load(string folder) => new(new Dictionary<Setting, IReadOnlyList<Obstacle>>
    {
        [Setting.MedievalFantasy] = ParseFile(Path.Combine(folder, "medfan.txt")),
        [Setting.ScienceFiction] = ParseFile(Path.Combine(folder, "sf.txt"))
    });

    public IReadOnlyList<Obstacle> Get(Setting setting) => _obstacles[setting];

    private static IReadOnlyList<Obstacle> ParseFile(string path) => Parse(File.ReadAllLines(path), Path.GetFileName(path));

    public static IReadOnlyList<Obstacle> Parse(IReadOnlyList<string> lines, string fileName)
    {
        var obstacles = new List<Obstacle>();
        Terrain? terrain = null;

        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index].Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            FormatException Error(string detail) => new($"{fileName}, ligne {index + 1} : {detail}");

            if (line.StartsWith('[') && line.EndsWith(']'))
            {
                terrain = Sections.TryGetValue(line[1..^1], out var found) ? found : throw Error("milieu inconnu.");
                continue;
            }

            var parts = line.Split('|', StringSplitOptions.TrimEntries);
            if (terrain is not Terrain current || parts.Length != 4)
            {
                throw Error("attendu \"Obstacle | Test | gain | échec\" sous une section [milieu].");
            }

            if (!int.TryParse(parts[2], out var gain) || gain < 1)
            {
                throw Error("le gain doit être un entier positif.");
            }

            var effect = parts[3].ToLowerInvariant() switch
            {
                "ecart" => FailureEffect.LoseGround,
                "malus" => FailureEffect.Penalty,
                "fin" => FailureEffect.EndChase,
                _ => throw Error("l'échec doit valoir ecart, malus ou fin.")
            };

            obstacles.Add(new Obstacle(current, parts[0], parts[1], gain, effect));
        }

        return obstacles;
    }
}
