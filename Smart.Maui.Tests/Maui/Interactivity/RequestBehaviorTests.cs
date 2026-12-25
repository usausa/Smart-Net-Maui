namespace Smart.Maui.Interactivity;

using System.ComponentModel;
using System.Runtime.CompilerServices;

using Microsoft.Maui.Controls;

using Smart.Mvvm.Messaging;

public sealed class RequestBehaviorTests
{
    [Fact]
    public void ExecutesActionWhileLoaded()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var request = new EventRequest<int>();
        var action = new RecordAction();
        var page = new ContentPage();
        page.Behaviors.Add(new EventRequestBehavior { Request = request, Actions = { action } });
        _ = new Window(page);

        // Act
        request.Request(1);

        // Assert
        Assert.Equal([1], action.Parameters);
    }

    [Fact]
    public void IgnoresRequestBeforeLoaded()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var request = new EventRequest<int>();
        var action = new RecordAction();
        var page = new ContentPage();
        page.Behaviors.Add(new EventRequestBehavior { Request = request, Actions = { action } });

        // Act
        request.Request(1);

        // Assert
        Assert.Empty(action.Parameters);
    }

    [Fact]
    public void ExecutesActionWhenAttachedAfterLoaded()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var request = new EventRequest<int>();
        var action = new RecordAction();
        var page = new ContentPage();
        _ = new Window(page);
        page.Behaviors.Add(new EventRequestBehavior { Request = request, Actions = { action } });

        // Act
        request.Request(1);

        // Assert
        Assert.Equal([1], action.Parameters);
    }

    [Fact]
    public void IgnoresRequestAfterUnloaded()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var request = new EventRequest<int>();
        var action = new RecordAction();
        var page = new ContentPage();
        page.Behaviors.Add(new EventRequestBehavior { Request = request, Actions = { action } });
        var window = new Window(page);
        request.Request(1);

        // Act
        window.Page = new ContentPage();
        request.Request(2);

        // Assert
        Assert.Equal([1], action.Parameters);
    }

    [Fact]
    public void ExecutesActionAgainWhenReloaded()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var request = new EventRequest<int>();
        var action = new RecordAction();
        var page = new ContentPage();
        page.Behaviors.Add(new EventRequestBehavior { Request = request, Actions = { action } });
        var window = new Window(page);
        request.Request(1);
        window.Page = new ContentPage();
        request.Request(2);

        // Act
        window.Page = page;
        request.Request(3);

        // Assert
        Assert.Equal([1, 3], action.Parameters);
    }

    [Fact]
    public void FollowsRequestChangedWhileLoaded()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var first = new EventRequest<int>();
        var second = new EventRequest<int>();
        var action = new RecordAction();
        var page = new ContentPage();
        var behavior = new EventRequestBehavior { Request = first, Actions = { action } };
        page.Behaviors.Add(behavior);
        _ = new Window(page);

        // Act
        behavior.Request = second;
        first.Request(1);
        second.Request(2);

        // Assert
        Assert.Equal([2], action.Parameters);
    }

    [Fact]
    public void CancelRequestBehaviorPassesEventArgs()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var request = new CancelRequest();
        var page = new ContentPage();
        page.Behaviors.Add(new CancelRequestBehavior { Request = request, Actions = { new RecordAction() } });
        _ = new Window(page);

        // Act
        var cancel = request.IsCancel();

        // Assert
        Assert.True(cancel);
    }

    [Fact]
    public void ResolveRequestBehaviorPassesEventArgs()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var request = new ResolveRequest<string>();
        var page = new ContentPage();
        page.Behaviors.Add(new ResolveRequestBehavior { Request = request, Actions = { new RecordAction() } });
        _ = new Window(page);

        // Act
        var result = request.Resolve();

        // Assert
        Assert.Equal("resolved", result);
    }

    [Fact]
    public void ReleasesBehaviorAfterDetached()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var request = new EventRequest<int>();
        var page = new ContentPage();
        _ = new Window(page);
        var reference = AttachAndDetach(page, request);

        // Act
        Collect();

        // Assert
        Assert.False(reference.IsAlive);
        GC.KeepAlive(page);
        GC.KeepAlive(request);
    }

    [Fact]
    public void ReleasesPageAfterUnloaded()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var request = new EventRequest<int>();
        var action = new RecordAction();
        var reference = OpenAndClose(request, action);

        // Act
        Collect();
        request.Request(2);

        // Assert
        Assert.False(reference.IsAlive);
        Assert.Equal([1], action.Parameters);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference AttachAndDetach(ContentPage page, EventRequest<int> request)
    {
        var behavior = new EventRequestBehavior { Request = request };
        page.Behaviors.Add(behavior);
        page.Behaviors.Remove(behavior);
        return new WeakReference(behavior);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference OpenAndClose(EventRequest<int> request, RecordAction action)
    {
        var page = new ContentPage();
        page.Behaviors.Add(new EventRequestBehavior { Request = request, Actions = { action } });
        var window = new Window(page);
        request.Request(1);
        window.Page = new ContentPage();
        return new WeakReference(page);
    }

    private static void Collect()
    {
        for (var i = 0; i < 3; i++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
    }

    private sealed class RecordAction : IAction
    {
        public List<object?> Parameters { get; } = [];

        public void Execute(BindableObject associatedObject, object? parameter)
        {
            Parameters.Add(parameter);
            if (parameter is CancelEventArgs cancel)
            {
                cancel.Cancel = true;
            }
            else if (parameter is ResolveEventArgs resolve)
            {
                resolve.Result = "resolved";
            }
        }
    }
}
