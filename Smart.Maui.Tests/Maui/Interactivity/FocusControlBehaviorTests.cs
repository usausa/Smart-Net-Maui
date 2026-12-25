namespace Smart.Maui.Interactivity;

using System.Runtime.CompilerServices;

using Microsoft.Maui.Controls;

using Smart.Maui.Messaging;

using SmartBehavior = Smart.Maui.Behavior;

public sealed class FocusControlBehaviorTests
{
    private static Entry Field(string key, bool focused = false)
    {
        var entry = new Entry();
        SmartBehavior.SetKey(entry, key);
        ((IView)entry).IsFocused = focused;
        return entry;
    }

    private static Entry Track(string key, List<IView> requested)
    {
        var entry = Field(key);
        entry.Handler = new FocusRecorder(requested);
        HandlerProperties.SetDisconnectPolicy(entry, HandlerDisconnectPolicy.Manual);
        return entry;
    }

    [Fact]
    public void FindsNamedFieldInLayout()
    {
        // Arrange
        var expected = Field("A");
        var root = new ContentView { Content = new VerticalStackLayout { Field("B"), expected } };

        // Act
        var target = FocusControlBehavior.FindTargetByName(root, "A");

        // Assert
        Assert.Same(expected, target);
    }

    [Fact]
    public void FindsNamedFieldInsideBorder()
    {
        // Arrange
        var expected = Field("A");
        var root = new ContentView { Content = new VerticalStackLayout { new Border { Content = expected } } };

        // Act
        var target = FocusControlBehavior.FindTargetByName(root, "A");

        // Assert
        Assert.Same(expected, target);
    }

    [Fact]
    public void FindsNamedFieldThatIsContentOfContentView()
    {
        // Arrange
        var expected = Field("A");
        var root = new ContentView { Content = new VerticalStackLayout { new ContentView { Content = expected } } };

        // Act
        var target = FocusControlBehavior.FindTargetByName(root, "A");

        // Assert
        Assert.Same(expected, target);
    }

    [Fact]
    public void SkipsHiddenAndDisabledNamedFields()
    {
        // Arrange
        var hidden = Field("A");
        hidden.IsVisible = false;
        var disabled = Field("A");
        disabled.IsEnabled = false;
        var expected = Field("A");
        var root = new ContentView
        {
            Content = new VerticalStackLayout
            {
                new Border { Content = hidden },
                new Border { Content = disabled },
                new Border { Content = expected }
            }
        };

        // Act
        var target = FocusControlBehavior.FindTargetByName(root, "A");

        // Assert
        Assert.Same(expected, target);
    }

    [Fact]
    public void ReturnsNullWhenNameIsMissing()
    {
        // Arrange
        var root = new ContentView { Content = new VerticalStackLayout { new Border { Content = Field("A") } } };

        // Act
        var target = FocusControlBehavior.FindTargetByName(root, "B");

        // Assert
        Assert.Null(target);
    }

    [Fact]
    public void FindsFocusedFieldInLayout()
    {
        // Arrange
        var root = new ContentView { Content = new VerticalStackLayout { Field("A"), Field("B", true) } };

        // Act
        var name = FocusControlBehavior.FindFocused(root);

        // Assert
        Assert.Equal("B", name);
    }

    [Fact]
    public void FindsFocusedFieldInsideBorder()
    {
        // Arrange
        var root = new ContentView
        {
            Content = new VerticalStackLayout
            {
                new Border { Content = Field("A") },
                new Border { Content = Field("B", true) }
            }
        };

        // Act
        var name = FocusControlBehavior.FindFocused(root);

        // Assert
        Assert.Equal("B", name);
    }

    [Fact]
    public void ReturnsNullWhenNothingIsFocused()
    {
        // Arrange
        var root = new ContentView { Content = new VerticalStackLayout { new Border { Content = Field("A") } } };

        // Act
        var name = FocusControlBehavior.FindFocused(root);

        // Assert
        Assert.Null(name);
    }

    [Fact]
    public void SearchesFieldsWithoutAllocation()
    {
        // Arrange
        var layout = new VerticalStackLayout();
        for (var i = 0; i < 100; i++)
        {
            layout.Add(new Border { Content = Field("A") });
        }

        var root = new ContentView { Content = layout };
        for (var i = 0; i < 10; i++)
        {
            FocusControlBehavior.FindTargetByName(root, "B");
            FocusControlBehavior.FindFocused(root);
        }

        // Act
        var before = GC.GetAllocatedBytesForCurrentThread();
        FocusControlBehavior.FindTargetByName(root, "B");
        FocusControlBehavior.FindFocused(root);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        // Assert
        Assert.InRange(allocated, 0, 99);
    }

    [Fact]
    public void FocusesRequestedFieldWhileLoaded()
    {
        // Arrange
        var dispatcher = TestDispatcher.Install();
        var controller = new FocusController();
        var requested = new List<IView>();
        var expected = Track("A", requested);
        var page = new ContentPage { Content = new VerticalStackLayout { Track("B", requested), expected } };
        page.Behaviors.Add(new FocusControlBehavior { Controller = controller });
        _ = new Window(page);

        // Act
        controller.FocusRequest("A");
        dispatcher.RunPending();

        // Assert
        Assert.Equal([expected], requested);
    }

    [Fact]
    public void ReportsFocusedFieldWhileLoaded()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var controller = new FocusController();
        var page = new ContentPage { Content = Field("A", true) };
        page.Behaviors.Add(new FocusControlBehavior { Controller = controller });
        _ = new Window(page);

        // Act
        var name = controller.FindRequest();

        // Assert
        Assert.Equal("A", name);
    }

    [Fact]
    public void IgnoresRequestBeforeLoaded()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var controller = new FocusController();
        var page = new ContentPage { Content = Field("A", true) };
        page.Behaviors.Add(new FocusControlBehavior { Controller = controller });

        // Act
        var name = controller.FindRequest();

        // Assert
        Assert.Null(name);
    }

    [Fact]
    public void ReportsFocusedFieldWhenAttachedAfterLoaded()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var controller = new FocusController();
        var page = new ContentPage { Content = Field("A", true) };
        _ = new Window(page);
        page.Behaviors.Add(new FocusControlBehavior { Controller = controller });

        // Act
        var name = controller.FindRequest();

        // Assert
        Assert.Equal("A", name);
    }

    [Fact]
    public void IgnoresRequestAfterUnloaded()
    {
        // Arrange
        var dispatcher = TestDispatcher.Install();
        var controller = new FocusController();
        var requested = new List<IView>();
        var field = Track("A", requested);
        var page = new ContentPage { Content = field };
        page.Behaviors.Add(new FocusControlBehavior { Controller = controller });
        var window = new Window(page);
        controller.FocusRequest("A");
        dispatcher.RunPending();

        // Act
        window.Page = new ContentPage();
        controller.FocusRequest("A");
        dispatcher.RunPending();

        // Assert
        Assert.Equal([field], requested);
    }

    [Fact]
    public void ReportsFocusedFieldOfCurrentPage()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var controller = new FocusController();
        var first = new ContentPage { Content = Field("A", true) };
        first.Behaviors.Add(new FocusControlBehavior { Controller = controller });
        var second = new ContentPage { Content = Field("B", true) };
        second.Behaviors.Add(new FocusControlBehavior { Controller = controller });
        var window = new Window(first);
        var names = new List<string?> { controller.FindRequest() };

        // Act
        window.Page = second;
        names.Add(controller.FindRequest());
        window.Page = first;
        names.Add(controller.FindRequest());

        // Assert
        Assert.Equal(["A", "B", "A"], names);
    }

    [Fact]
    public void FollowsControllerChangedWhileLoaded()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var first = new FocusController();
        var second = new FocusController();
        var page = new ContentPage { Content = Field("A", true) };
        var behavior = new FocusControlBehavior { Controller = first };
        page.Behaviors.Add(behavior);
        _ = new Window(page);

        // Act
        behavior.Controller = second;

        // Assert
        Assert.Null(first.FindRequest());
        Assert.Equal("A", second.FindRequest());
    }

    [Fact]
    public void ReleasesBehaviorAfterDetached()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var controller = new FocusController();
        var page = new ContentPage();
        _ = new Window(page);
        var reference = AttachAndDetach(page, controller);

        // Act
        Collect();

        // Assert
        Assert.False(reference.IsAlive);
        GC.KeepAlive(page);
        GC.KeepAlive(controller);
    }

    [Fact]
    public void ReleasesPageAfterUnloaded()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var controller = new FocusController();
        var reference = OpenAndClose(controller);

        // Act
        Collect();
        var name = controller.FindRequest();

        // Assert
        Assert.False(reference.IsAlive);
        Assert.Null(name);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference AttachAndDetach(ContentPage page, FocusController controller)
    {
        var behavior = new FocusControlBehavior { Controller = controller };
        page.Behaviors.Add(behavior);
        page.Behaviors.Remove(behavior);
        return new WeakReference(behavior);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference OpenAndClose(FocusController controller)
    {
        var page = new ContentPage { Content = Field("A", true) };
        page.Behaviors.Add(new FocusControlBehavior { Controller = controller });
        var window = new Window(page);
        Assert.Equal("A", controller.FindRequest());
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
}
