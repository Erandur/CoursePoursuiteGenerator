using CommunityToolkit.Mvvm.ComponentModel;

namespace CoursePoursuiteGenerator.Presentation.ViewModels;

public sealed record NavigationItem(string Title, ObservableObject ViewModel);
