namespace Smart.Maui.Interactivity;

using Smart.Maui.Messaging;

public sealed class CollectionControlBehavior : BehaviorBase<VisualElement>
{
    public static readonly BindableProperty ControllerProperty = BindableProperty.Create(
        nameof(Controller),
        typeof(CollectionController),
        typeof(CollectionControlBehavior),
        propertyChanged: HandleControllerPropertyChanged);

    public CollectionController? Controller
    {
        get => (CollectionController)GetValue(ControllerProperty);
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

    private void AddRequested(CollectionController? controller)
    {
        if (controller is not null)
        {
            controller.ScrollRequested += OnScrollRequested;
        }
    }

    private void RemoveRequested(CollectionController? controller)
    {
        if (controller is not null)
        {
            controller.ScrollRequested -= OnScrollRequested;
        }
    }

    private static void HandleControllerPropertyChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        if (oldValue == newValue)
        {
            return;
        }

        var behavior = (CollectionControlBehavior)bindable;
        if (!behavior.subscribed)
        {
            return;
        }

        behavior.RemoveRequested(oldValue as CollectionController);
        behavior.AddRequested(newValue as CollectionController);
    }

    private void OnScrollRequested(object? sender, CollectionScrollEventArgs e)
    {
        if (AssociatedObject is not CollectionView view)
        {
            return;
        }

        view.ScrollTo(e.Index, e.GroupIndex, e.Position, e.Animate);
    }
}
