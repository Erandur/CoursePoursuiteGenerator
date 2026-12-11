using CoursePoursuiteGenerator.Application;
using CoursePoursuiteGenerator.Domain;

namespace CoursePoursuiteGenerator.Presentation.ViewModels;

/// <summary>Poursuite préparée, transmise de l'écran de préparation à l'écran de jeu.</summary>
public sealed record ChaseSetup(
    Setting Setting,
    IReadOnlyList<string> Terrains,
    ChaseRulesDto Rules,
    IReadOnlyList<ObstacleDto> Obstacles);
