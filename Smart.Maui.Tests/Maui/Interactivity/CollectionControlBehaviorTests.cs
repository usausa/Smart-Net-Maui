namespace Smart.Maui.Interactivity;

using System.Runtime.CompilerServices;

using Microsoft.Maui.Controls;
using Microsoft.Maui.Handlers;

using Smart.Maui.Messaging;

public sealed class CollectionControlBehaviorTests
{
    private static CollectionView Track(List<int> requested)
    {
        var view = new CollectionView { ItemsSource = new[] { 0, 1, 2, 3 }, Handler = new StubHandler() };
        view.ScrollToRequested += (_, e) => requested.Add(e.Index);
        HandlerProperties.SetDisconnectPolicy(view, HandlerDisconnectPolicy.Manual);
        return view;
    }

    [Fact]
    public void ScrollsWhileLoaded()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var controller = new CollectionController();
        var requested = new List<int>();
        var view = Track(requested);
        view.Behaviors.Add(new CollectionControlBehavior { Controller = controller });
        _ = new Window(new ContentPage { Content = view });

        // Act
        controller.ScrollRequest(1);

        // Assert
        Assert.Equal([1], requested);
    }

    [Fact]
    public void IgnoresRequestBeforeLoaded()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var controller = new CollectionController();
        var requested = new List<int>();
        var view = Track(requested);
        view.Behaviors.Add(new CollectionControlBehavior { Controller = controller });

        // Act
        controller.ScrollRequest(1);

        // Assert
        Assert.Empty(requested);
    }

    [Fact]
    public void ScrollsWhenAttachedAfterLoaded()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var controller = new CollectionController();
        var requested = new List<int>();
        var view = Track(requested);
        _ = new Window(new ContentPage { Content = view });
        view.Behaviors.Add(new CollectionControlBehavior { Controller = controller });

        // Act
        controller.ScrollRequest(1);

        // Assert
        Assert.Equal([1], requested);
    }

    [Fact]
    public void IgnoresRequestAfterUnloaded()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var controller = new CollectionController();
        var requested = new List<int>();
        var view = Track(requested);
        view.Behaviors.Add(new CollectionControlBehavior { Controller = controller });
        var window = new Window(new ContentPage { Content = view });
        controller.ScrollRequest(1);

        // Act
        window.Page = new ContentPage();
        controller.ScrollRequest(2);

        // Assert
        Assert.Equal([1], requested);
    }

    [Fact]
    public void ScrollsAgainWhenReloaded()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var controller = new CollectionController();
        var requested = new List<int>();
        var view = Track(requested);
        view.Behaviors.Add(new CollectionControlBehavior { Controller = controller });
        var page = new ContentPage { Content = view };
        var window = new Window(page);
        controller.ScrollRequest(1);
        window.Page = new ContentPage();
        controller.ScrollRequest(2);

        // Act
        window.Page = page;
        controller.ScrollRequest(3);

        // Assert
        Assert.Equal([1, 3], requested);
    }

    [Fact]
    public void FollowsControllerChangedWhileLoaded()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var first = new CollectionController();
        var second = new CollectionController();
        var requested = new List<int>();
        var view = Track(requested);
        var behavior = new CollectionControlBehavior { Controller = first };
        view.Behaviors.Add(behavior);
        _ = new Window(new ContentPage { Content = view });

        // Act
        behavior.Controller = second;
        first.ScrollRequest(1);
        second.ScrollRequest(2);

        // Assert
        Assert.Equal([2], requested);
    }

    [Fact]
    public void ReleasesBehaviorAfterDetached()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var controller = new CollectionController();
        var view = new CollectionView();
        _ = new Window(new ContentPage { Content = view });
        var reference = AttachAndDetach(view, controller);

        // Act
        Collect();

        // Assert
        Assert.False(reference.IsAlive);
        GC.KeepAlive(view);
        GC.KeepAlive(controller);
    }

    [Fact]
    public void ReleasesViewAfterUnloaded()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var controller = new CollectionController();
        var requested = new List<int>();
        var reference = OpenAndClose(controller, requested);

        // Act
        Collect();
        controller.ScrollRequest(2);

        // Assert
        Assert.False(reference.IsAlive);
        Assert.Equal([1], requested);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference AttachAndDetach(CollectionView view, CollectionController controller)
    {
        var behavior = new CollectionControlBehavior { Controller = controller };
        view.Behaviors.Add(behavior);
        view.Behaviors.Remove(behavior);
        return new WeakReference(behavior);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference OpenAndClose(CollectionController controller, List<int> requested)
    {
        var view = Track(requested);
        view.Behaviors.Add(new CollectionControlBehavior { Controller = controller });
        var window = new Window(new ContentPage { Content = view });
        controller.ScrollRequest(1);
        window.Page = new ContentPage();
        return new WeakReference(view);
    }

    private static void Collect()
    {
        for (var i = 0; i < 3; i++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
    }

    private sealed class StubHandler() : ViewHandler<IView, object>(ViewMapper)
    {
        protected override object CreatePlatformView() => new();
    }
}
