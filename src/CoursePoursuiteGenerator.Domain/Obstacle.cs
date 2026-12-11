namespace CoursePoursuiteGenerator.Domain;

public sealed record Obstacle(string Terrain, string Title, string Test, int SuccessGain, FailureEffect FailureEffect);
