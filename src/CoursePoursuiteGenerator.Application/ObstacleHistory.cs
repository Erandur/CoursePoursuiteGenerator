using CoursePoursuiteGenerator.Domain;

namespace CoursePoursuiteGenerator.Application;

/// <summary>
/// Mémorise l'ordre dans lequel les obstacles ont été joués, d'une séance à l'autre.
/// Un fichier texte, une ligne par obstacle, du plus ancien au plus récent.
/// </summary>
public sealed class ObstacleHistory
{
    private readonly string _path;
    private readonly List<string> _entries;

    public ObstacleHistory(string path)
    {
        _path = path;
        _entries = Read(path);
    }

    /// <summary>Rang du dernier passage, -1 si l'obstacle n'a jamais été joué.</summary>
    public int Rank(Setting setting, string title) => _entries.IndexOf(Key(setting, title));

    /// <summary>Renvoie false si l'historique n'a pas pu être enregistré sur le disque.</summary>
    public bool Add(Setting setting, IEnumerable<string> titles)
    {
        foreach (var title in titles)
        {
            var key = Key(setting, title);
            _entries.Remove(key);
            _entries.Add(key);
        }

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_path))!);
            File.WriteAllLines(_path, _entries);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    // Un historique illisible ne doit pas empêcher de jouer : on repart d'une liste vide.
    private static List<string> Read(string path)
    {
        try
        {
            return File.Exists(path) ? [.. File.ReadAllLines(path)] : [];
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    private static string Key(Setting setting, string title) => $"{setting}|{title}";
}
