namespace Smart.Maui.Interactivity;

using Microsoft.Maui.Controls;

public sealed class AppLifecycleBehaviorTests
{
    [Fact]
    public void NotifiesPageOfWindow()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var lifecycle = new Lifecycle();
        IWindow window = new Window(CreatePage(lifecycle));

        // Act
        window.Created();
        window.Activated();
        window.Deactivated();
        window.Stopped();
        window.Resumed();
        window.Destroying();

        // Assert
        Assert.Equal(["Created", "Activated", "Deactivated", "Stopped", "Resumed", "Destroying"], lifecycle.Events);
    }

    [Fact]
    public void NotifiesPageInNavigationPage()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var lifecycle = new Lifecycle();
        IWindow window = new Window(new NavigationPage(CreatePage(lifecycle)));

        // Act
        window.Created();
        window.Stopped();

        // Assert
        Assert.Equal(["Created", "Stopped"], lifecycle.Events);
    }

    [Fact]
    public void NotifiesPageInTabbedPage()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var lifecycle = new Lifecycle();
        IWindow window = new Window(new TabbedPage { Children = { CreatePage(lifecycle) } });

        // Act
        window.Stopped();

        // Assert
        Assert.Equal(["Stopped"], lifecycle.Events);
    }

    [Fact]
    public void NotifiesPageInShell()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var lifecycle = new Lifecycle();
        IWindow window = new Window(new Shell { Items = { new ShellContent { Content = CreatePage(lifecycle) } } });

        // Act
        window.Stopped();

        // Assert
        Assert.Equal(["Stopped"], lifecycle.Events);
    }

    [Fact]
    public void DoesNotNotifyRemovedPage()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var lifecycle = new Lifecycle();
        var page = CreatePage(lifecycle);
        var tabbedPage = new TabbedPage { Children = { page } };
        IWindow window = new Window(tabbedPage);

        // Act
        tabbedPage.Children.Remove(page);
        window.Stopped();

        // Assert
        Assert.Empty(lifecycle.Events);
    }

    [Fact]
    public void DoesNotNotifyAfterDetached()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var lifecycle = new Lifecycle();
        var page = CreatePage(lifecycle);
        IWindow window = new Window(page);

        // Act
        page.Behaviors.Clear();
        window.Stopped();

        // Assert
        Assert.Empty(lifecycle.Events);
    }

    private static ContentPage CreatePage(Lifecycle lifecycle) => new()
    {
        BindingContext = lifecycle,
        Behaviors = { new AppLifecycleBehavior() }
    };

    private sealed class Lifecycle : IAppLifecycle
    {
        public List<string> Events { get; } = [];

        public void OnCreated() => Events.Add("Created");

        public void OnActivated() => Events.Add("Activated");

        public void OnDeactivated() => Events.Add("Deactivated");

        public void OnStopped() => Events.Add("Stopped");

        public void OnResumed() => Events.Add("Resumed");

        public void OnDestroying() => Events.Add("Destroying");
    }
}
