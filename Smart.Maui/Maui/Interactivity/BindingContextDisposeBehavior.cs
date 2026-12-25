namespace Smart.Maui.Interactivity;

public sealed class BindingContextDisposeBehavior : BehaviorBase<NavigationPage>
{
    protected override void OnAttachedTo(NavigationPage bindable)
    {
        base.OnAttachedTo(bindable);

        bindable.Popped += OnPopped;
        bindable.PoppedToRoot += OnPoppedToRoot;
    }

    protected override void OnDetachingFrom(NavigationPage bindable)
    {
        bindable.Popped -= OnPopped;
        bindable.PoppedToRoot -= OnPoppedToRoot;

        base.OnDetachingFrom(bindable);
    }

    private static void OnPopped(object? sender, NavigationEventArgs e)
    {
        (e.Page.BindingContext as IDisposable)?.Dispose();
    }

    private static void OnPoppedToRoot(object? sender, NavigationEventArgs e)
    {
        foreach (var page in ((PoppedToRootEventArgs)e).PoppedPages.Reverse())
        {
            (page.BindingContext as IDisposable)?.Dispose();
        }
    }
}
