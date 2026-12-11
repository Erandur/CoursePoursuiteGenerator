using CommunityToolkit.Mvvm.ComponentModel;

namespace CoursePoursuiteGenerator.Presentation.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public MainViewModel(SetupViewModel setup, ChaseViewModel chase)
    {
        NavigationItems = [new("Préparation", setup), new("Poursuite", chase)];
        _selectedItem = NavigationItems[0];

        // Un tableau généré ouvre l'écran de jeu, sauf si le meneur garde la partie en cours.
        setup.ChaseRequested += (_, request) =>
        {
            if (chase.Start(request))
            {
                SelectedItem = NavigationItems[1];
            }
        };
    }

    public IReadOnlyList<NavigationItem> NavigationItems { get; }

    public string Version { get; } = typeof(MainViewModel).Assembly.GetName().Version?.ToString() ?? "";

    [ObservableProperty]
    private NavigationItem _selectedItem;
}
