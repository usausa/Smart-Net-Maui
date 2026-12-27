namespace Smart.Maui.Interactivity;

using System.ComponentModel;

using Smart.Maui;

public sealed class AppLifecycleBehavior : BehaviorBase<Page>
{
    private Page? page;

    private Window? window;

    protected override void OnAttachedTo(Page bindable)
    {
        base.OnAttachedTo(bindable);

        bindable.PropertyChanged += BindableOnPropertyChanged;

        page = bindable;

        AttachEvent(page.Window);
    }

    protected override void OnDetachingFrom(Page bindable)
    {
        if (page is not null)
        {
            page.PropertyChanged -= BindableOnPropertyChanged;
        }

        page = null;

        DetachEvent();

        base.OnDetachingFrom(bindable);
    }

    private void BindableOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Page.Window))
        {
            DetachEvent();
            AttachEvent(page?.Window);
        }
    }

    private void AttachEvent(Window? w)
    {
        if (w is null)
        {
            return;
        }

        window = w;
        window.Created += WindowOnCreated;
        window.Activated += WindowOnActivated;
        window.Deactivated += WindowOnDeactivated;
        window.Stopped += WindowOnStopped;
        window.Resumed += WindowOnResumed;
        window.Destroying += WindowOnDestroying;
    }

    private void DetachEvent()
    {
        if (window is null)
        {
            return;
        }

        window.Created -= WindowOnCreated;
        window.Activated -= WindowOnActivated;
        window.Deactivated -= WindowOnDeactivated;
        window.Stopped -= WindowOnStopped;
        window.Resumed -= WindowOnResumed;
        window.Destroying -= WindowOnDestroying;
        window = null;
    }

    private void WindowOnCreated(object? sender, EventArgs e)
    {
        if (page?.BindingContext is IAppLifecycle lifecycle)
        {
            lifecycle.OnCreated();
        }
    }

    private void WindowOnActivated(object? sender, EventArgs e)
    {
        if (page?.BindingContext is IAppLifecycle lifecycle)
        {
            lifecycle.OnActivated();
        }
    }

    private void WindowOnDeactivated(object? sender, EventArgs e)
    {
        if (page?.BindingContext is IAppLifecycle lifecycle)
        {
            lifecycle.OnDeactivated();
        }
    }

    private void WindowOnStopped(object? sender, EventArgs e)
    {
        if (page?.BindingContext is IAppLifecycle lifecycle)
        {
            lifecycle.OnStopped();
        }
    }

    private void WindowOnResumed(object? sender, EventArgs e)
    {
        if (page?.BindingContext is IAppLifecycle lifecycle)
        {
            lifecycle.OnResumed();
        }
    }

    private void WindowOnDestroying(object? sender, EventArgs e)
    {
        if (page?.BindingContext is IAppLifecycle lifecycle)
        {
            lifecycle.OnDestroying();
        }
    }
}
