namespace Smart.Maui.Animations;

public enum FadeDirection
{
    Up,
    Down
}

public sealed class FadeToAnimation : AnimationBase
{
    public static readonly BindableProperty OpacityProperty = BindableProperty.Create(
        nameof(Opacity),
        typeof(double),
        typeof(FadeToAnimation),
        0.0d);

    public double Opacity
    {
        get => (double)GetValue(OpacityProperty);
        set => SetValue(OpacityProperty, value);
    }

    protected override Task BeginAnimation(VisualElement target)
    {
        return target.FadeToAsync(Opacity, Duration, Easing);
    }
}

public sealed class FadeInAnimation : AnimationBase
{
    public static readonly BindableProperty DirectionProperty = BindableProperty.Create(
        nameof(Direction),
        typeof(FadeDirection),
        typeof(FadeInAnimation),
        FadeDirection.Up);

    public FadeDirection Direction
    {
        get => (FadeDirection)GetValue(DirectionProperty);
        set => SetValue(DirectionProperty, value);
    }

    public FadeInAnimation()
    {
        Easing = Easing.CubicOut;
    }

    protected override Task BeginAnimation(VisualElement target)
    {
        return FadeHelper.Begin(target, 0, 1, (Direction == FadeDirection.Up) ? 50 : -50, 0, Duration, Easing);
    }
}

public sealed class FadeOutAnimation : AnimationBase
{
    public static readonly BindableProperty DirectionProperty = BindableProperty.Create(
        nameof(Direction),
        typeof(FadeDirection),
        typeof(FadeOutAnimation),
        FadeDirection.Up);

    public FadeDirection Direction
    {
        get => (FadeDirection)GetValue(DirectionProperty);
        set => SetValue(DirectionProperty, value);
    }

    public FadeOutAnimation()
    {
        Easing = Easing.CubicIn;
    }

    protected override Task BeginAnimation(VisualElement target)
    {
        return FadeHelper.Begin(target, 1, 0, 0, (Direction == FadeDirection.Up) ? 50 : -50, Duration, Easing);
    }
}

internal static class FadeHelper
{
    private const string AnimationName = "Fade";

    public static async Task Begin(VisualElement target, double fromOpacity, double toOpacity, double fromOffset, double toOffset, uint duration, Easing easing)
    {
        var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        await target.Dispatcher.DispatchAsync(() =>
        {
            target.AbortAnimation(AnimationName);

            var translationY = target.TranslationY;
            var animation = new Animation();
            animation.WithConcurrent(x => target.Opacity = x, fromOpacity, toOpacity, easing);
            animation.WithConcurrent(x => target.TranslationY = x, translationY + fromOffset, translationY + toOffset, easing);
            target.Animate(AnimationName, animation, 16, duration, finished: (_, _) =>
            {
                target.TranslationY = translationY;
                tcs.TrySetResult();
            });
        }).ConfigureAwait(false);
        await tcs.Task.ConfigureAwait(false);
    }
}
