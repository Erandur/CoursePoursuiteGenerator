namespace CoursePoursuiteGenerator.Domain;

public sealed record Obstacle(Terrain Terrain, string Title, string Test, int SuccessGain, FailureEffect FailureEffect);
