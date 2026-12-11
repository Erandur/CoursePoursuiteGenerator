namespace CoursePoursuiteGenerator.Presentation.ViewModels.Options;

public sealed record Choice<T>(string Label, T Value)
{
    public override string ToString() => Label;
}
