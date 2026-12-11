using CoursePoursuiteGenerator.Domain;

namespace CoursePoursuiteGenerator.Tests;

public class ChaseResolverTests
{
    private static PlayedRound Round(RoundResult result, FailureEffect effect = FailureEffect.LoseGround, int gain = 1) =>
        new(new Obstacle(Terrain.Alleys, "o", "t", gain, effect), result);

    private static ChaseStatus Resolve(PlayerRole role, int start, int target, params PlayedRound[] rounds) =>
        ChaseResolver.Resolve(new ChaseRules(role, 10, start, target), rounds);

    private static PlayedRound[] Alternate(int count) => Enumerable.Range(0, count)
        .Select(i => Round(i % 2 == 0 ? RoundResult.Success : RoundResult.Failure)).ToArray();

    [Fact]
    public void Fugitives_AreCaughtWhenGapReachesZero()
    {
        var status = Resolve(PlayerRole.Fugitives, 2, 4, Round(RoundResult.Failure), Round(RoundResult.Failure));

        Assert.Equal(ChaseState.Defeat, status.State);
        Assert.Equal(DefeatReason.Caught, status.Reason);
    }

    [Fact]
    public void Fugitives_DoNotWinBeforeTheLastRound()
    {
        var status = Resolve(PlayerRole.Fugitives, 3, 4, Round(RoundResult.Success), Round(RoundResult.Success));

        Assert.Equal(ChaseState.Running, status.State);
        Assert.Equal(5, status.Gap);
    }

    [Theory]
    [InlineData(3, ChaseState.Victory, DefeatReason.None)]
    [InlineData(4, ChaseState.Defeat, DefeatReason.GapTooSmall)]
    public void Fugitives_AreJudgedOnTheTargetAfterTenRounds(int target, ChaseState state, DefeatReason reason)
    {
        var status = Resolve(PlayerRole.Fugitives, 3, target, Alternate(10));

        Assert.Equal(state, status.State);
        Assert.Equal(reason, status.Reason);
    }

    [Fact]
    public void Pursuers_WinAsSoonAsTheGapIsClosed()
    {
        var status = Resolve(PlayerRole.Pursuers, 2, 0, Round(RoundResult.CriticalSuccess));

        Assert.Equal(ChaseState.Victory, status.State);
    }

    [Fact]
    public void Pursuers_LoseWhenTheQuarryStillLeadsAfterTenRounds()
    {
        var status = Resolve(PlayerRole.Pursuers, 3, 0, Alternate(10));

        Assert.Equal(DefeatReason.QuarryEscaped, status.Reason);
    }

    [Fact]
    public void PenaltyObstacle_KeepsTheGapAndFlagsTheNextRound()
    {
        var status = Resolve(PlayerRole.Fugitives, 3, 4, Round(RoundResult.Failure, FailureEffect.Penalty));

        Assert.Equal(3, status.Gap);
        Assert.True(status.PenaltyPending);
    }

    [Fact]
    public void EndChaseObstacle_StopsTheChaseAndIgnoresLaterRounds()
    {
        var status = Resolve(PlayerRole.Fugitives, 5, 4,
            Round(RoundResult.Failure, FailureEffect.EndChase), Round(RoundResult.Success));

        Assert.Equal(DefeatReason.ObstacleFailed, status.Reason);
        Assert.Equal(1, status.RoundsPlayed);
    }
}
