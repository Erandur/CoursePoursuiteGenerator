namespace CoursePoursuiteGenerator.Domain;

/// <summary>Tire les obstacles en répartissant les rounds entre les milieux choisis.</summary>
public sealed class ObstaclePicker(Random random)
{
    public IReadOnlyList<Obstacle> Pick(IReadOnlyList<Obstacle> pool, int count)
    {
        var queues = pool
            .GroupBy(o => o.Terrain)
            .Select(group => new Queue<Obstacle>(Shuffle(group)))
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
    public Obstacle? PickReplacement(IReadOnlyList<Obstacle> pool, IReadOnlyCollection<string> usedTitles)
    {
        var candidates = pool.Where(o => !usedTitles.Contains(o.Title)).ToList();
        return candidates.Count == 0 ? null : candidates[random.Next(candidates.Count)];
    }

    private List<T> Shuffle<T>(IEnumerable<T> source)
    {
        var items = source.ToArray();
        random.Shuffle(items);
        return [.. items];
    }
}
