namespace Smart.Maui.Validation;

using Smart.Maui.Interactivity;
using Smart.Maui.Messaging;
using Smart.Maui.ViewModels;
using Smart.Mvvm.ViewModels;

public sealed class ValidationFocusBehavior : BehaviorBase<VisualElement>
{
    public static readonly BindableProperty RequestProperty = BindableProperty.Create(
        nameof(Request),
        typeof(ValidationFocusRequest),
        typeof(ValidationFocusBehavior),
        propertyChanged: HandleRequestPropertyChanged);

    public static readonly BindableProperty TargetProperty = BindableProperty.Create(
        nameof(Target),
        typeof(ErrorInfo),
        typeof(ValidationFocusBehavior));

    public ValidationFocusRequest? Request
    {
        get => (ValidationFocusRequest)GetValue(RequestProperty);
        set => SetValue(RequestProperty, value);
    }

    public ErrorInfo? Target
    {
        get => (ErrorInfo)GetValue(TargetProperty);
        set => SetValue(TargetProperty, value);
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

    private void AddRequested(ValidationFocusRequest? request)
    {
        if (request is not null)
        {
            request.FocusRequested += OnFocusRequested;
        }
    }

    private void RemoveRequested(ValidationFocusRequest? request)
    {
        if (request is not null)
        {
            request.FocusRequested -= OnFocusRequested;
        }
    }

    private static void HandleRequestPropertyChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        if (oldValue == newValue)
        {
            return;
        }

        var behavior = (ValidationFocusBehavior)bindable;
        if (!behavior.subscribed)
        {
            return;
        }

        behavior.RemoveRequested(oldValue as ValidationFocusRequest);
        behavior.AddRequested(newValue as ValidationFocusRequest);
    }

    private void OnFocusRequested(object? sender, EventArgs e)
    {
        Dispatcher.Dispatch(() =>
        {
            var root = AssociatedObject;
            if (root is null)
            {
                return;
            }

            var errorInfo = Target ?? (BindingContext is ExtendViewModelBase vm ? vm.Errors : null);
            if (errorInfo is null)
            {
                return;
            }

            var target = FindTarget(root, errorInfo);
            target?.Focus();
        });
    }

    public static VisualElement? FindTarget(VisualElement parent, ErrorInfo errorInfo)
    {
        if (!parent.IsEnabled || !parent.IsVisible)
        {
            return null;
        }

        return FindTargetInChildren(parent, errorInfo);
    }

    private static VisualElement? FindTargetInChildren(IVisualTreeElement parent, ErrorInfo errorInfo)
    {
        var children = parent.GetVisualChildren();
        var count = children.Count;
        for (var i = 0; i < count; i++)
        {
            if (children[i] is not VisualElement { IsEnabled: true, IsVisible: true } visual)
            {
                continue;
            }

            var key = Behavior.GetKey(visual);
            if (!String.IsNullOrEmpty(key) && errorInfo.Contains(key))
            {
                return visual;
            }

            var result = FindTargetInChildren(visual, errorInfo);
            if (result is not null)
            {
                return result;
            }
        }

        return null;
    }
}
