using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CoursePoursuiteGenerator.Application;
using CoursePoursuiteGenerator.Domain;
using CoursePoursuiteGenerator.Presentation.ViewModels.Options;

namespace CoursePoursuiteGenerator.Presentation.ViewModels;

public partial class SetupViewModel : ObservableObject
{
    private readonly ChaseService _chaseService;

    public SetupViewModel(ChaseService chaseService)
    {
        _chaseService = chaseService;
        _selectedSetting = SettingChoices[0];
        _selectedRole = RoleChoices[0];
        _selectedDifficulty = DifficultyChoices[1];
        ApplyDefaultRules();
        LoadTerrains();
    }

    public event EventHandler<ChaseSetup>? ChaseRequested;

    public IReadOnlyList<Choice<Setting>> SettingChoices { get; } =
    [
        new("Médiéval fantastique", Setting.MedievalFantasy),
        new("Science-fiction", Setting.ScienceFiction)
    ];

    public IReadOnlyList<Choice<PlayerRole>> RoleChoices { get; } =
    [
        new("Les joueurs fuient", PlayerRole.Fugitives),
        new("Les joueurs poursuivent", PlayerRole.Pursuers)
    ];

    public IReadOnlyList<Choice<Difficulty>> DifficultyChoices { get; } =
    [
        new("Facile", Difficulty.Easy),
        new("Normale", Difficulty.Normal),
        new("Difficile", Difficulty.Hard)
    ];

    public IReadOnlyList<int> GapChoices { get; } = [.. Enumerable.Range(1, 12)];

    public ObservableCollection<CheckableOption<string>> Terrains { get; } = [];

    [ObservableProperty]
    private Choice<Setting> _selectedSetting;

    partial void OnSelectedSettingChanged(Choice<Setting> value) => LoadTerrains();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PlayersFlee))]
    private Choice<PlayerRole> _selectedRole;

    partial void OnSelectedRoleChanged(Choice<PlayerRole> value) => ApplyDefaultRules();

    [ObservableProperty]
    private Choice<Difficulty> _selectedDifficulty;

    partial void OnSelectedDifficultyChanged(Choice<Difficulty> value) => ApplyDefaultRules();

    public bool PlayersFlee => SelectedRole.Value == PlayerRole.Fugitives;

    [ObservableProperty]
    private int _startGap;

    [ObservableProperty]
    private int _targetGap;

    [ObservableProperty]
    private string? _errorMessage;

    private void LoadTerrains()
    {
        var checkedTerrains = Terrains.Where(t => t.IsChecked).Select(t => t.Value).ToHashSet();
        var terrains = _chaseService.GetTerrains(SelectedSetting.Value);

        // Chaque univers a ses propres milieux : si aucun n'était coché ici, on coche le premier.
        if (!terrains.Any(checkedTerrains.Contains) && terrains.Count > 0)
        {
            checkedTerrains.Add(terrains[0]);
        }

        Terrains.Clear();
        foreach (var terrain in terrains)
        {
            Terrains.Add(new CheckableOption<string>(terrain, terrain, checkedTerrains.Contains(terrain)));
        }
    }

    private void ApplyDefaultRules()
    {
        var defaults = _chaseService.GetDefaultRules(SelectedRole.Value, SelectedDifficulty.Value);
        StartGap = defaults.StartGap;
        TargetGap = defaults.TargetGap;
    }

    [RelayCommand]
    private void Generate()
    {
        ErrorMessage = null;
        var terrains = Terrains.Where(t => t.IsChecked).Select(t => t.Value).ToList();
        if (terrains.Count == 0)
        {
            ErrorMessage = "Cochez au moins un milieu.";
            return;
        }

        IReadOnlyList<ObstacleDto> obstacles;
        try
        {
            obstacles = _chaseService.Generate(SelectedSetting.Value, terrains);
        }
        catch (InvalidOperationException ex)
        {
            ErrorMessage = ex.Message;
            return;
        }

        var rules = new ChaseRulesDto(SelectedRole.Value, StartGap, TargetGap);
        ChaseRequested?.Invoke(this, new ChaseSetup(SelectedSetting.Value, terrains, rules, obstacles));
    }
}
