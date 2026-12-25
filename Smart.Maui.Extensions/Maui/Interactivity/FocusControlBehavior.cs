namespace Smart.Maui.Interactivity;

using Smart.Maui.Messaging;

public sealed class FocusControlBehavior : BehaviorBase<VisualElement>
{
    public static readonly BindableProperty ControllerProperty = BindableProperty.Create(
        nameof(Controller),
        typeof(FocusController),
        typeof(FocusControlBehavior),
        propertyChanged: HandleControllerPropertyChanged);

    public FocusController? Controller
    {
        get => (FocusController)GetValue(ControllerProperty);
        set => SetValue(ControllerProperty, value);
    }

    private bool subscribed;

    protected override void OnAttachedTo(VisualElement bindable)
    {
        base.OnAttachedTo(bindable);

        bindable.Loaded += OnLoaded;
        bindable.Unloaded += OnUnloaded;

        if (bindable.IsLoaded)
        {
            Subscribe();
        }
    }

    protected override void OnDetachingFrom(VisualElement bindable)
    {
        Unsubscribe();

        bindable.Loaded -= OnLoaded;
        bindable.Unloaded -= OnUnloaded;

        base.OnDetachingFrom(bindable);
    }

    private void OnLoaded(object? sender, EventArgs e) => Subscribe();

    private void OnUnloaded(object? sender, EventArgs e) => Unsubscribe();

    private void Subscribe()
    {
        if (subscribed)
        {
            return;
        }

        subscribed = true;
        AddRequested(Controller);
    }

    private void Unsubscribe()
    {
        if (!subscribed)
        {
            return;
        }

        subscribed = false;
        RemoveRequested(Controller);
    }

    private void AddRequested(FocusController? controller)
    {
        if (controller is not null)
        {
            controller.FocusRequested += OnFocusRequested;
            controller.FindRequested += OnFindRequested;
        }
    }

    private void RemoveRequested(FocusController? controller)
    {
        if (controller is not null)
        {
            controller.FocusRequested -= OnFocusRequested;
            controller.FindRequested -= OnFindRequested;
        }
    }

    private static void HandleControllerPropertyChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        if (oldValue == newValue)
        {
            return;
        }

        var behavior = (FocusControlBehavior)bindable;
        if (!behavior.subscribed)
        {
            return;
        }

        behavior.RemoveRequested(oldValue as FocusController);
        behavior.AddRequested(newValue as FocusController);
    }

    private void OnFocusRequested(object? sender, EventArgs<string> e)
    {
        Dispatcher.Dispatch(() =>
        {
            var root = AssociatedObject;
            if (root is null)
            {
                return;
            }

            var target = FindTargetByName(root, e.Data);
            target?.Focus();
        });
    }

    public static VisualElement? FindTargetByName(VisualElement parent, string name)
    {
        if (!parent.IsEnabled || !parent.IsVisible)
        {
            return null;
        }

        return FindTargetByNameInChildren(parent, name);
    }

    private static VisualElement? FindTargetByNameInChildren(IVisualTreeElement parent, string name)
    {
        var children = parent.GetVisualChildren();
        var count = children.Count;
        for (var i = 0; i < count; i++)
        {
            if (children[i] is not VisualElement { IsEnabled: true, IsVisible: true } visual)
            {
                continue;
            }

            if (Behavior.GetKey(visual) == name)
            {
                return visual;
            }

            var result = FindTargetByNameInChildren(visual, name);
            if (result is not null)
            {
                return result;
            }
        }

        return null;
    }

    private void OnFindRequested(object? sender, FocusFindEventArgs e)
    {
        var root = AssociatedObject;
        if (root is null)
        {
            return;
        }

        e.Name = FindFocused(root);
    }

    public static string? FindFocused(VisualElement parent)
    {
        if (!parent.IsEnabled || !parent.IsVisible)
        {
            return null;
        }

        return FindFocusedInChildren(parent);
    }

    private static string? FindFocusedInChildren(IVisualTreeElement parent)
    {
        var children = parent.GetVisualChildren();
        var count = children.Count;
        for (var i = 0; i < count; i++)
        {
            if (children[i] is not VisualElement { IsEnabled: true, IsVisible: true } visual)
            {
                continue;
            }

            if (visual.IsFocused)
            {
                return Behavior.GetKey(visual);
            }

            var result = FindFocusedInChildren(visual);
            if (result is not null)
            {
                return result;
            }
        }

        return null;
    }
}
