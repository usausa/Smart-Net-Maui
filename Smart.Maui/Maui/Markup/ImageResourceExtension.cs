namespace Smart.Maui.Markup;

using Microsoft.Maui.Controls.Xaml;

[RequireService([typeof(IRootObjectProvider)])]
[ContentProperty("Source")]
public sealed class ImageResourceExtension : IMarkupExtension
{
    public string? Source { get; set; }

    public object? ProvideValue(IServiceProvider serviceProvider)
    {
        if (Source is null)
        {
            return null;
        }

        var root = (serviceProvider.GetService(typeof(IRootObjectProvider)) as IRootObjectProvider)?.RootObject ?? Application.Current;
        return ImageSource.FromResource(Source, root?.GetType().Assembly);
    }
}
