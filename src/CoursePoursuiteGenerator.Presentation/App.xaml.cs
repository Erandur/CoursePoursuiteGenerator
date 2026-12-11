using System.IO;
using System.Windows;
using CoursePoursuiteGenerator.Application;
using CoursePoursuiteGenerator.Domain;
using CoursePoursuiteGenerator.Presentation.ViewModels;
using CoursePoursuiteGenerator.Presentation.Views;

namespace CoursePoursuiteGenerator.Presentation;

public partial class App : System.Windows.Application
{
    /// <summary>Racine de composition : les objets sont assemblés ici, sans conteneur.</summary>
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        ObstacleCatalog catalog;
        try
        {
            catalog = ObstacleCatalog.Load(Path.Combine(AppContext.BaseDirectory, "Data"));
        }
        catch (Exception ex) when (ex is IOException or FormatException or UnauthorizedAccessException)
        {
            System.Windows.MessageBox.Show(
                $"Impossible de lire les tables d'obstacles.\n{ex.Message}",
                "Course-poursuite", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
            return;
        }

        var chaseService = new ChaseService(catalog, new ObstaclePicker(Random.Shared));
        var viewModel = new MainViewModel(new SetupViewModel(chaseService), new ChaseViewModel(chaseService));
        new MainWindow(viewModel).Show();
    }
}
