namespace Smart.Maui.Interactivity;

using Smart.Mvvm.Messaging;

public abstract class RequestBehaviorBase<TEventArgs> : ActionBehaviorBase<VisualElement>
    where TEventArgs : EventArgs
{
    public static readonly BindableProperty RequestProperty = BindableProperty.Create(
        nameof(Request),
        typeof(IEventRequest<TEventArgs>),
        typeof(RequestBehaviorBase<TEventArgs>),
        propertyChanged: HandleRequestPropertyChanged);

    public IEventRequest<TEventArgs>? Request
    {
        get => (IEventRequest<TEventArgs>)GetValue(RequestProperty);
        set => SetValue(RequestProperty, value);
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
        AddRequested(Request);
    }

    private void Unsubscribe()
    {
        if (!subscribed)
        {
            return;
        }

        subscribed = false;
        RemoveRequested(Request);
    }

    private void AddRequested(IEventRequest<TEventArgs>? request)
    {
        if (request is not null)
        {
            request.Requested += EventRequestOnRequested;
        }
    }

    private void RemoveRequested(IEventRequest<TEventArgs>? request)
    {
        if (request is not null)
        {
            request.Requested -= EventRequestOnRequested;
        }
    }

    private static void HandleRequestPropertyChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        if (oldValue == newValue)
        {
            return;
        }

        var behavior = (RequestBehaviorBase<TEventArgs>)bindable;
        if (!behavior.subscribed)
        {
            return;
        }

        behavior.RemoveRequested(oldValue as IEventRequest<TEventArgs>);
        behavior.AddRequested(newValue as IEventRequest<TEventArgs>);
    }

    private void EventRequestOnRequested(object? sender, TEventArgs e)
    {
        OnEventRequest(sender, e);
    }

    protected abstract void OnEventRequest(object? sender, TEventArgs e);
}
