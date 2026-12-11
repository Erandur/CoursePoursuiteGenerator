using CommunityToolkit.Mvvm.ComponentModel;

namespace CoursePoursuiteGenerator.Presentation.ViewModels.Options;

public partial class CheckableOption<T>(T value, string label, bool isChecked) : ObservableObject
{
    public T Value { get; } = value;

    public string Label { get; } = label;

    [ObservableProperty]
    private bool _isChecked = isChecked;
}
