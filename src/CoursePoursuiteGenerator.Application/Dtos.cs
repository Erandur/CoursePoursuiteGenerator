using CoursePoursuiteGenerator.Domain;

namespace CoursePoursuiteGenerator.Application;

public sealed record ObstacleDto(Terrain Terrain, string Title, string Test, int SuccessGain, FailureEffect FailureEffect);

public sealed record ChaseRulesDto(PlayerRole Role, int StartGap, int TargetGap);

public sealed record PlayedRoundDto(ObstacleDto Obstacle, RoundResult Result);

public sealed record ChaseStatusDto(
    ChaseState State,
    DefeatReason Reason,
    int Gap,
    int RoundsPlayed,
    bool PenaltyPending,
    IReadOnlyList<int> GapHistory);
