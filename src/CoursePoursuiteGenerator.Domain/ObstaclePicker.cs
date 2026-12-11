namespace CoursePoursuiteGenerator.Domain;

/// <summary>
/// Tire les obstacles en répartissant les rounds entre les milieux choisis. <c>recency</c> donne le
/// rang du dernier passage d'un obstacle (plus il est grand, plus c'est récent ; -1 : jamais joué).
/// Les obstacles jamais joués sortent d'abord, puis les plus anciens.
/// </summary>
public sealed class ObstaclePicker(Random random)
{
    public IReadOnlyList<Obstacle> Pick(IReadOnlyList<Obstacle> pool, int count, Func<Obstacle, int> recency)
    {
        var queues = pool
            .GroupBy(o => o.Terrain)
            // OrderBy est un tri stable : le hasard du mélange départage les obstacles de même rang.
            .Select(group => new Queue<Obstacle>(Shuffle(group).OrderBy(recency)))
            .ToList();
        queues = Shuffle(queues);

        var picked = new List<Obstacle>();
        while (picked.Count < count && queues.Any(q => q.Count > 0))
        {
            foreach (var queue in queues)
            {
                if (picked.Count < count && queue.Count > 0)
                {
                    picked.Add(queue.Dequeue());
                }
            }
        }

        return Shuffle(picked);
    }

    /// <summary>Renvoie un obstacle absent du tableau, ou null s'il n'y en a plus.</summary>
    public Obstacle? PickReplacement(
        IReadOnlyList<Obstacle> pool, IReadOnlyCollection<string> usedTitles, Func<Obstacle, int> recency) =>
        Shuffle(pool.Where(o => !usedTitles.Contains(o.Title))).OrderBy(recency).FirstOrDefault();

    private List<T> Shuffle<T>(IEnumerable<T> source)
    {
        var items = source.ToArray();
        random.Shuffle(items);
        return [.. items];
    }
}
