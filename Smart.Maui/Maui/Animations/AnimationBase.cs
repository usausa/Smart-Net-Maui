namespace Smart.Maui.Animations;

public abstract class AnimationBase : BindableObject
{
    public static readonly BindableProperty TargetProperty = BindableProperty.Create(
        nameof(Target),
        typeof(VisualElement),
        typeof(AnimationBase));

    public static readonly BindableProperty DelayProperty = BindableProperty.Create(
        nameof(Delay),
        typeof(int),
        typeof(AnimationBase),
        0);

    public static readonly BindableProperty DurationProperty = BindableProperty.Create(
        nameof(Duration),
        typeof(uint),
        typeof(AnimationBase),
        250u);

    public static readonly BindableProperty EasingProperty = BindableProperty.Create(
        nameof(Easing),
        typeof(Easing),
        typeof(AnimationBase),
        Easing.Linear);

    public VisualElement? Target
    {
        get => (VisualElement)GetValue(TargetProperty);
        set => SetValue(TargetProperty, value);
    }

    public int Delay
    {
        get => (int)GetValue(DelayProperty);
        set => SetValue(DelayProperty, value);
    }

    public uint Duration
    {
        get => (uint)GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    public Easing Easing
    {
        get => (Easing)GetValue(EasingProperty);
        set => SetValue(EasingProperty, value);
    }

    public Task Begin() => Target is null ? Task.CompletedTask : Begin(Target);

    internal async Task Begin(VisualElement target)
    {
        if (Delay > 0)
        {
            await Task.Delay(Delay).ConfigureAwait(true);
        }

        await BeginAnimation(target).ConfigureAwait(false);
    }

    protected abstract Task BeginAnimation(VisualElement target);
}
