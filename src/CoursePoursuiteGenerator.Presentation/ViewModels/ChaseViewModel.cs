using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CoursePoursuiteGenerator.Application;
using CoursePoursuiteGenerator.Domain;
using CoursePoursuiteGenerator.Presentation.ViewModels.Editors;

namespace CoursePoursuiteGenerator.Presentation.ViewModels;

public partial class ChaseViewModel(ChaseService chaseService) : ObservableObject
{
    // Paramètres figés à la génération : modifier la préparation ne change pas la partie en cours.
    private ChaseSetup? _setup;

    public ObservableCollection<RoundEntryViewModel> Rounds { get; } = [];

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string _statusTitle = "Aucune poursuite en cours";

    [ObservableProperty]
    private string _statusDetail = "Ouvrez l'écran Préparation, puis générez le tableau.";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsVictory))]
    [NotifyPropertyChangedFor(nameof(IsDefeat))]
    private ChaseState _state = ChaseState.Running;

    public bool IsVictory => State == ChaseState.Victory;

    public bool IsDefeat => State == ChaseState.Defeat;

    /// <summary>Installe un nouveau tableau. Renvoie false si le meneur garde la partie en cours.</summary>
    public bool Start(ChaseSetup setup)
    {
        var inProgress = State == ChaseState.Running && Rounds.Any(r => r.Result is not null);
        if (inProgress && System.Windows.MessageBox.Show(
                "La poursuite en cours sera perdue. Générer un nouveau tableau ?", "Course-poursuite",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
        {
            return false;
        }

        _setup = setup;
        ErrorMessage = null;
        Rounds.Clear();
        for (var i = 0; i < setup.Obstacles.Count; i++)
        {
            Rounds.Add(new RoundEntryViewModel(i + 1, setup.Setting, setup.Obstacles[i]));
        }

        Refresh();
        return true;
    }

    private bool CanRecord() => Rounds.Count > 0 && State == ChaseState.Running;

    [RelayCommand(CanExecute = nameof(CanRecord))]
    private void Record(RoundResult result)
    {
        var round = Rounds.First(r => r.Result is null);
        round.SetResult(result);
        Refresh();
        Remember([round]);
    }

    private bool CanUndo() => Rounds.Any(r => r.Result is not null);

    [RelayCommand(CanExecute = nameof(CanUndo))]
    private void Undo()
    {
        Rounds.Last(r => r.Result is not null).SetResult(null);
        Refresh();
    }

    [RelayCommand]
    private void Reroll(RoundEntryViewModel round)
    {
        if (_setup is null)
        {
            return;
        }

        ErrorMessage = null;
        var used = Rounds.Select(r => r.Obstacle.Title).ToHashSet();
        var replacement = chaseService.PickReplacement(_setup.Setting, _setup.Terrains, used);
        if (replacement is null)
        {
            ErrorMessage = "Plus aucun obstacle inutilisé dans les milieux choisis.";
            return;
        }

        round.Obstacle = replacement;
    }

    private bool CanCopy() => Rounds.Count > 0;

    /// <summary>Copie le tableau avec des tabulations, pour le coller dans un tableur.</summary>
    [RelayCommand(CanExecute = nameof(CanCopy))]
    private void Copy()
    {
        ErrorMessage = null;
        var text = new StringBuilder("Round\tMilieu\tObstacle\tTest suggéré\tSuccès\tÉchec\n");
        foreach (var round in Rounds)
        {
            // L'apostrophe évite qu'un tableur interprète +1 ou -1 comme un nombre ou une formule.
            text.Append($"{round.Number}\t{round.TerrainText}\t{round.Obstacle.Title}\t{round.Obstacle.Test}\t'{round.SuccessText}\t'{round.FailureText}\n");
        }

        try
        {
            Clipboard.SetText(text.ToString());
            // Un tableau copié est destiné à être joué ailleurs : il compte comme joué.
            Remember(Rounds);
        }
        catch (ExternalException)
        {
            ErrorMessage = "Le presse-papiers est occupé par une autre application. Réessayez.";
        }
    }

    private void Remember(IEnumerable<RoundEntryViewModel> rounds)
    {
        if (_setup is not null && !chaseService.MarkPlayed(_setup.Setting, rounds.Select(r => r.Obstacle)))
        {
            ErrorMessage = "L'historique des obstacles joués n'a pas pu être enregistré.";
        }
    }

    private void Refresh()
    {
        if (_setup is null)
        {
            return;
        }

        var rules = _setup.Rules;
        var played = Rounds
            .Where(r => r.Result is not null)
            .Select(r => new PlayedRoundDto(r.Obstacle, r.Result!.Value));
        var status = chaseService.Resolve(rules, played);
        State = status.State;

        foreach (var round in Rounds)
        {
            var index = round.Number - 1;
            round.GapText = index < status.GapHistory.Count ? status.GapHistory[index].ToString() : "";
            round.IsCurrent = status.State == ChaseState.Running && index == status.RoundsPlayed;
            round.CanReroll = status.State == ChaseState.Running && round.Result is null;
        }

        var goal = rules.Role == PlayerRole.Fugitives
            ? $"Objectif : un écart d'au moins {rules.TargetGap} après {ChaseService.RoundCount} rounds. À 0, vous êtes rattrapés."
            : $"Objectif : ramener l'écart à 0 en {ChaseService.RoundCount} rounds.";

        StatusTitle = status.State switch
        {
            ChaseState.Victory when rules.Role == PlayerRole.Fugitives => "Victoire : les fuyards s'échappent",
            ChaseState.Victory => "Victoire : la cible est rattrapée",
            ChaseState.Defeat => status.Reason switch
            {
                DefeatReason.Caught => "Échec : rattrapés par les poursuivants",
                DefeatReason.GapTooSmall => "Échec : l'écart est insuffisant",
                DefeatReason.QuarryEscaped => "Échec : la cible s'échappe",
                _ => "Échec : l'obstacle met fin à la poursuite"
            },
            _ => $"Round {status.RoundsPlayed + 1} / {ChaseService.RoundCount}    Écart : {status.Gap}"
        };

        StatusDetail = status.PenaltyPending ? $"{goal}\nMalus sur le test de ce round." : goal;

        RecordCommand.NotifyCanExecuteChanged();
        UndoCommand.NotifyCanExecuteChanged();
        CopyCommand.NotifyCanExecuteChanged();
    }
}
