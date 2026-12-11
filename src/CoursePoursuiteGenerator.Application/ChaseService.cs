using CoursePoursuiteGenerator.Domain;

namespace CoursePoursuiteGenerator.Application;

public sealed class ChaseService(ObstacleCatalog catalog, ObstaclePicker picker, ObstacleHistory history)
{
    public const int RoundCount = 10;

    public IReadOnlyList<string> GetTerrains(Setting setting) => catalog.GetTerrains(setting);

    public IReadOnlyList<ObstacleDto> Generate(Setting setting, IReadOnlyCollection<string> terrains)
    {
        var pool = Pool(setting, terrains);
        if (pool.Count < RoundCount)
        {
            throw new InvalidOperationException(
                $"Il faut au moins {RoundCount} obstacles dans les milieux choisis ({pool.Count} disponibles).");
        }

        return picker.Pick(pool, RoundCount, Recency(setting)).Select(ToDto).ToList();
    }

    public ObstacleDto? PickReplacement(Setting setting, IReadOnlyCollection<string> terrains, IReadOnlyCollection<string> usedTitles)
    {
        var obstacle = picker.PickReplacement(Pool(setting, terrains), usedTitles, Recency(setting));
        return obstacle is null ? null : ToDto(obstacle);
    }

    /// <summary>Retient des obstacles joués, pour les tirer en dernier la fois suivante.</summary>
    public bool MarkPlayed(Setting setting, IEnumerable<ObstacleDto> obstacles) =>
        history.Add(setting, obstacles.Select(o => o.Title));

    /// <summary>Valeurs proposées par défaut ; le meneur peut ensuite les modifier.</summary>
    public ChaseRulesDto GetDefaultRules(PlayerRole role, Difficulty difficulty) => (role, difficulty) switch
    {
        (PlayerRole.Fugitives, Difficulty.Easy) => new(role, 4, 4),
        (PlayerRole.Fugitives, Difficulty.Normal) => new(role, 3, 4),
        (PlayerRole.Fugitives, Difficulty.Hard) => new(role, 2, 5),
        (PlayerRole.Pursuers, Difficulty.Easy) => new(role, 2, 0),
        (PlayerRole.Pursuers, Difficulty.Normal) => new(role, 3, 0),
        (PlayerRole.Pursuers, Difficulty.Hard) => new(role, 4, 0),
        _ => throw new ArgumentOutOfRangeException(nameof(difficulty))
    };

    public ChaseStatusDto Resolve(ChaseRulesDto rules, IEnumerable<PlayedRoundDto> playedRounds)
    {
        var status = ChaseResolver.Resolve(
            new ChaseRules(rules.Role, RoundCount, rules.StartGap, rules.TargetGap),
            playedRounds.Select(r => new PlayedRound(ToEntity(r.Obstacle), r.Result)).ToList());

        return new ChaseStatusDto(
            status.State, status.Reason, status.Gap, status.RoundsPlayed, status.PenaltyPending, status.GapHistory);
    }

    private Func<Obstacle, int> Recency(Setting setting) => o => history.Rank(setting, o.Title);

    private List<Obstacle> Pool(Setting setting, IReadOnlyCollection<string> terrains) =>
        catalog.Get(setting).Where(o => terrains.Contains(o.Terrain)).ToList();

    private static ObstacleDto ToDto(Obstacle o) => new(o.Terrain, o.Title, o.Test, o.SuccessGain, o.FailureEffect);

    private static Obstacle ToEntity(ObstacleDto o) => new(o.Terrain, o.Title, o.Test, o.SuccessGain, o.FailureEffect);
}
