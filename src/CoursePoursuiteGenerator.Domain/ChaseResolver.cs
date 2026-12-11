namespace CoursePoursuiteGenerator.Domain;

/// <summary>
/// Règles d'une poursuite. L'écart est la distance entre fuyards et poursuivants.
/// <paramref name="TargetGap"/> n'est utilisé que lorsque les joueurs fuient.
/// </summary>
public sealed record ChaseRules(PlayerRole Role, int Rounds, int StartGap, int TargetGap);

public sealed record PlayedRound(Obstacle Obstacle, RoundResult Result);

public sealed record ChaseStatus(
    ChaseState State,
    DefeatReason Reason,
    int Gap,
    int RoundsPlayed,
    bool PenaltyPending,
    IReadOnlyList<int> GapHistory);

/// <summary>
/// Calcule l'état d'une poursuite à partir de la liste des rounds joués. La classe est sans état :
/// annuler un round revient à recalculer avec un élément de moins.
/// </summary>
public static class ChaseResolver
{
    public static ChaseStatus Resolve(ChaseRules rules, IReadOnlyList<PlayedRound> playedRounds)
    {
        var gap = rules.StartGap;
        var state = ChaseState.Running;
        var reason = DefeatReason.None;
        var penaltyPending = false;
        var history = new List<int>();

        foreach (var round in playedRounds.Take(rules.Rounds))
        {
            if (state != ChaseState.Running)
            {
                break;
            }

            var succeeded = round.Result is RoundResult.CriticalSuccess or RoundResult.Success;
            var progress = ComputeProgress(round);

            // Pour des fuyards un progrès creuse l'écart, pour des poursuivants il le réduit.
            gap = Math.Max(0, rules.Role == PlayerRole.Fugitives ? gap + progress : gap - progress);
            history.Add(gap);
            penaltyPending = !succeeded && round.Obstacle.FailureEffect == FailureEffect.Penalty;

            if (!succeeded && round.Obstacle.FailureEffect == FailureEffect.EndChase)
            {
                state = ChaseState.Defeat;
                reason = DefeatReason.ObstacleFailed;
            }
            else if (gap == 0)
            {
                state = rules.Role == PlayerRole.Fugitives ? ChaseState.Defeat : ChaseState.Victory;
                reason = rules.Role == PlayerRole.Fugitives ? DefeatReason.Caught : DefeatReason.None;
            }
        }

        if (state == ChaseState.Running && history.Count == rules.Rounds)
        {
            if (rules.Role == PlayerRole.Pursuers)
            {
                state = ChaseState.Defeat;
                reason = DefeatReason.QuarryEscaped;
            }
            else if (gap >= rules.TargetGap)
            {
                state = ChaseState.Victory;
            }
            else
            {
                state = ChaseState.Defeat;
                reason = DefeatReason.GapTooSmall;
            }
        }

        return new ChaseStatus(state, reason, gap, history.Count, penaltyPending && state == ChaseState.Running, history);
    }

    private static int ComputeProgress(PlayedRound round) => round.Result switch
    {
        RoundResult.CriticalSuccess => round.Obstacle.SuccessGain + 1,
        RoundResult.Success => round.Obstacle.SuccessGain,
        RoundResult.Failure => round.Obstacle.FailureEffect == FailureEffect.LoseGround ? -1 : 0,
        RoundResult.CriticalFailure => round.Obstacle.FailureEffect == FailureEffect.LoseGround ? -2 : -1,
        _ => throw new ArgumentOutOfRangeException(nameof(round))
    };
}
