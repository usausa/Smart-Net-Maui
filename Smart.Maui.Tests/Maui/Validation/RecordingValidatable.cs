namespace Smart.Maui.Validation;

using Smart.Maui.ViewModels;

internal sealed class RecordingValidatable : IValidatable
{
    public List<string> Names { get; } = [];

    public void Validate(string name) => Names.Add(name);
}
