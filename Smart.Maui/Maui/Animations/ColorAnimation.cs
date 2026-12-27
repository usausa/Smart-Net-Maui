namespace Smart.Maui.Animations;

public sealed class ColorAnimation : AnimationBase
{
    public static readonly BindableProperty ToColorProperty = BindableProperty.Create(
        nameof(ToColor),
        typeof(Color),
        typeof(ColorAnimation),
        Colors.Transparent);

    public Color ToColor
    {
        get => (Color)GetValue(ToColorProperty);
        set => SetValue(ToColorProperty, value);
    }

    protected override Task BeginAnimation(VisualElement target)
    {
        var fromColor = target.BackgroundColor ?? ToColor.WithAlpha(0);
        return target.ColorTo(fromColor, ToColor, c => target.BackgroundColor = c, Duration, Easing);
    }
}
