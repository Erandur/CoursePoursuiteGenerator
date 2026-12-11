using CommunityToolkit.Mvvm.ComponentModel;
using CoursePoursuiteGenerator.Application;
using CoursePoursuiteGenerator.Domain;

namespace CoursePoursuiteGenerator.Presentation.ViewModels.Editors;

/// <summary>Une ligne du tableau : un obstacle et le résultat saisi par le meneur.</summary>
public partial class RoundEntryViewModel(int number, Setting setting, ObstacleDto obstacle) : ObservableObject
{
    public int Number { get; } = number;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TerrainText))]
    [NotifyPropertyChangedFor(nameof(SuccessText))]
    [NotifyPropertyChangedFor(nameof(FailureText))]
    private ObstacleDto _obstacle = obstacle;

    public string TerrainText => TerrainLabels.Get(setting, Obstacle.Terrain);

    public string SuccessText => $"+{Obstacle.SuccessGain}";

    public string FailureText => Obstacle.FailureEffect switch
    {
        FailureEffect.LoseGround => "-1",
        FailureEffect.Penalty => "Malus au prochain test",
        FailureEffect.EndChase => "Fin de la poursuite",
        _ => throw new InvalidOperationException()
    };

    public RoundResult? Result { get; private set; }

    [ObservableProperty]
    private string _resultText = "";

    [ObservableProperty]
    private string _gapText = "";

    [ObservableProperty]
    private bool _isCurrent;

    [ObservableProperty]
    private bool _canReroll = true;

    public void SetResult(RoundResult? result)
    {
        Result = result;
        ResultText = result switch
        {
            RoundResult.CriticalSuccess => "Réussite critique",
            RoundResult.Success => "Réussite",
            RoundResult.Failure => "Échec",
            RoundResult.CriticalFailure => "Échec critique",
            _ => ""
        };
    }
}
