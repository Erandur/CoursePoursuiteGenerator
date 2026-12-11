namespace CoursePoursuiteGenerator.Domain;

public enum Setting { MedievalFantasy, ScienceFiction }

public enum Terrain
{
    Alleys, Marketplace, Docks, UpperCity, Countryside,
    Forest, Mountains, Caves, Sewers, Stronghold
}

/// <summary>Camp des personnages joueurs.</summary>
public enum PlayerRole { Fugitives, Pursuers }

public enum Difficulty { Easy, Normal, Hard }

public enum FailureEffect { LoseGround, Penalty, EndChase }

public enum RoundResult { CriticalSuccess, Success, Failure, CriticalFailure }

public enum ChaseState { Running, Victory, Defeat }

public enum DefeatReason { None, Caught, GapTooSmall, QuarryEscaped, ObstacleFailed }
