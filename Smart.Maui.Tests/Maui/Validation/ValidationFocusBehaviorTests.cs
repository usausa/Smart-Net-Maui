namespace Smart.Maui.Validation;

using System.Runtime.CompilerServices;

using Microsoft.Maui.Controls;

using Smart.Maui.Interactivity;
using Smart.Maui.Messaging;
using Smart.Mvvm.ViewModels;

using SmartBehavior = Smart.Maui.Behavior;

public sealed class ValidationFocusBehaviorTests
{
    private sealed class TestViewModel : ViewModelBase;

    private static Entry Field(string key)
    {
        var entry = new Entry();
        SmartBehavior.SetKey(entry, key);
        return entry;
    }

    private static Entry Track(string key, List<IView> requested)
    {
        var entry = Field(key);
        entry.Handler = new FocusRecorder(requested);
        HandlerProperties.SetDisconnectPolicy(entry, HandlerDisconnectPolicy.Manual);
        return entry;
    }

    private static ErrorInfo Errors(params string[] keys)
    {
        var errors = new ErrorInfo();
        foreach (var key in keys)
        {
            errors.AddError(key, "error");
        }
        return errors;
    }

    [Fact]
    public void FindsFieldInLayout()
    {
        // Arrange
        var expected = Field("A");
        var root = new ContentView { Content = new VerticalStackLayout { Field("B"), expected } };
        using var errors = Errors("A");

        // Act
        var target = ValidationFocusBehavior.FindTarget(root, errors);

        // Assert
        Assert.Same(expected, target);
    }

    [Fact]
    public void FindsFieldInsideBorder()
    {
        // Arrange
        var expected = Field("A");
        var root = new ContentView { Content = new VerticalStackLayout { new Border { Content = expected } } };
        using var errors = Errors("A");

        // Act
        var target = ValidationFocusBehavior.FindTarget(root, errors);

        // Assert
        Assert.Same(expected, target);
    }

    [Fact]
    public void FindsFieldThatIsContentOfContentView()
    {
        // Arrange
        var expected = Field("A");
        var root = new ContentView { Content = new VerticalStackLayout { new ContentView { Content = expected } } };
        using var errors = Errors("A");

        // Act
        var target = ValidationFocusBehavior.FindTarget(root, errors);

        // Assert
        Assert.Same(expected, target);
    }

    [Fact]
    public void FindsFieldInsideBorderInScrollView()
    {
        // Arrange
        var expected = Field("A");
        var root = new ContentView { Content = new ScrollView { Content = new VerticalStackLayout { new Border { Content = expected } } } };
        using var errors = Errors("A");

        // Act
        var target = ValidationFocusBehavior.FindTarget(root, errors);

        // Assert
        Assert.Same(expected, target);
    }

    [Fact]
    public void FindsFieldInsideTemplatedContentView()
    {
        // Arrange
        TestDispatcher.Install();
        var expected = Field("A");
        var card = new ContentView
        {
            ControlTemplate = new ControlTemplate(static () => new Border { Content = new ContentPresenter() }),
            Content = new VerticalStackLayout { new Border { Content = expected } }
        };
        var root = new ContentView { Content = new VerticalStackLayout { card } };
        using var errors = Errors("A");

        // Act
        var target = ValidationFocusBehavior.FindTarget(root, errors);

        // Assert
        Assert.Same(expected, target);
    }

    [Fact]
    public void ReturnsFirstFieldWithError()
    {
        // Arrange
        var expected = Field("B");
        var root = new ContentView
        {
            Content = new VerticalStackLayout
            {
                new Border { Content = Field("A") },
                new Border { Content = expected },
                new Border { Content = Field("C") }
            }
        };
        using var errors = Errors("C", "B");

        // Act
        var target = ValidationFocusBehavior.FindTarget(root, errors);

        // Assert
        Assert.Same(expected, target);
    }

    [Fact]
    public void SkipsHiddenAndDisabledFields()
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
        using var errors = Errors("A");

        // Act
        var target = ValidationFocusBehavior.FindTarget(root, errors);

        // Assert
        Assert.Same(expected, target);
    }

    [Fact]
    public void SkipsFieldsInsideHiddenContainer()
    {
        // Arrange
        var expected = Field("A");
        var root = new ContentView
        {
            Content = new VerticalStackLayout
            {
                new Border { IsVisible = false, Content = Field("A") },
                new Border { Content = expected }
            }
        };
        using var errors = Errors("A");

        // Act
        var target = ValidationFocusBehavior.FindTarget(root, errors);

        // Assert
        Assert.Same(expected, target);
    }

    [Fact]
    public void ReturnsNullWithoutError()
    {
        // Arrange
        var root = new ContentView { Content = new VerticalStackLayout { new Border { Content = Field("A") } } };
        using var errors = Errors("B");

        // Act
        var target = ValidationFocusBehavior.FindTarget(root, errors);

        // Assert
        Assert.Null(target);
    }

    [Fact]
    public void SearchesFieldsWithoutAllocation()
    {
        // Arrange
        var layout = new VerticalStackLayout();
        for (var i = 0; i < 100; i++)
        {
            layout.Add(new Border { Content = Field("B") });
        }

        var root = new ContentView { Content = layout };
        using var errors = Errors("A");
        for (var i = 0; i < 10; i++)
        {
            ValidationFocusBehavior.FindTarget(root, errors);
        }

        // Act
        var before = GC.GetAllocatedBytesForCurrentThread();
        ValidationFocusBehavior.FindTarget(root, errors);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        // Assert
        Assert.InRange(allocated, 0, 99);
    }

    [Fact]
    public void FocusesFieldWithErrorWhileLoaded()
    {
        // Arrange
        var dispatcher = TestDispatcher.Install();
        var request = new ValidationFocusRequest();
        using var errors = Errors("A");
        var requested = new List<IView>();
        var expected = Track("A", requested);
        var page = new ContentPage { Content = new VerticalStackLayout { Track("B", requested), expected } };
        page.Behaviors.Add(new ValidationFocusBehavior { Request = request, Target = errors });
        _ = new Window(page);

        // Act
        request.FocusRequest();
        dispatcher.RunPending();

        // Assert
        Assert.Equal([expected], requested);
    }

    [Fact]
    public void FocusesFieldWithErrorOfViewModel()
    {
        // Arrange
        var dispatcher = TestDispatcher.Install();
        var request = new ValidationFocusRequest();
        using var viewModel = new TestViewModel();
        viewModel.Errors.AddError("A", "error");
        var requested = new List<IView>();
        var expected = Track("A", requested);
        var page = new ContentPage { BindingContext = viewModel, Content = expected };
        page.Behaviors.Add(new ValidationFocusBehavior { Request = request });
        _ = new Window(page);

        // Act
        request.FocusRequest();
        dispatcher.RunPending();

        // Assert
        Assert.Equal([expected], requested);
    }

    [Fact]
    public void IgnoresRequestBeforeLoaded()
    {
        // Arrange
        var dispatcher = TestDispatcher.Install();
        var request = new ValidationFocusRequest();
        using var errors = Errors("A");
        var requested = new List<IView>();
        var page = new ContentPage { Content = Track("A", requested) };
        page.Behaviors.Add(new ValidationFocusBehavior { Request = request, Target = errors });

        // Act
        request.FocusRequest();
        dispatcher.RunPending();

        // Assert
        Assert.Empty(requested);
    }

    [Fact]
    public void FocusesFieldWithErrorWhenAttachedAfterLoaded()
    {
        // Arrange
        var dispatcher = TestDispatcher.Install();
        var request = new ValidationFocusRequest();
        using var errors = Errors("A");
        var requested = new List<IView>();
        var expected = Track("A", requested);
        var page = new ContentPage { Content = expected };
        _ = new Window(page);
        page.Behaviors.Add(new ValidationFocusBehavior { Request = request, Target = errors });

        // Act
        request.FocusRequest();
        dispatcher.RunPending();

        // Assert
        Assert.Equal([expected], requested);
    }

    [Fact]
    public void IgnoresRequestAfterUnloaded()
    {
        // Arrange
        var dispatcher = TestDispatcher.Install();
        var request = new ValidationFocusRequest();
        using var errors = Errors("A");
        var requested = new List<IView>();
        var field = Track("A", requested);
        var page = new ContentPage { Content = field };
        page.Behaviors.Add(new ValidationFocusBehavior { Request = request, Target = errors });
        var window = new Window(page);
        request.FocusRequest();
        dispatcher.RunPending();

        // Act
        window.Page = new ContentPage();
        request.FocusRequest();
        dispatcher.RunPending();

        // Assert
        Assert.Equal([field], requested);
    }

    [Fact]
    public void FocusesFieldWithErrorAgainWhenReloaded()
    {
        // Arrange
        var dispatcher = TestDispatcher.Install();
        var request = new ValidationFocusRequest();
        using var errors = Errors("A");
        var requested = new List<IView>();
        var field = Track("A", requested);
        var page = new ContentPage { Content = field };
        page.Behaviors.Add(new ValidationFocusBehavior { Request = request, Target = errors });
        var window = new Window(page);
        request.FocusRequest();
        dispatcher.RunPending();
        window.Page = new ContentPage();
        request.FocusRequest();
        dispatcher.RunPending();

        // Act
        window.Page = page;
        request.FocusRequest();
        dispatcher.RunPending();

        // Assert
        Assert.Equal([field, field], requested);
    }

    [Fact]
    public void FollowsRequestChangedWhileLoaded()
    {
        // Arrange
        var dispatcher = TestDispatcher.Install();
        var first = new ValidationFocusRequest();
        var second = new ValidationFocusRequest();
        using var errors = Errors("A");
        var requested = new List<IView>();
        var expected = Track("A", requested);
        var page = new ContentPage { Content = expected };
        var behavior = new ValidationFocusBehavior { Request = first, Target = errors };
        page.Behaviors.Add(behavior);
        _ = new Window(page);
        behavior.Request = second;

        // Act
        first.FocusRequest();
        dispatcher.RunPending();
        var count = requested.Count;
        second.FocusRequest();
        dispatcher.RunPending();

        // Assert
        Assert.Equal(0, count);
        Assert.Equal([expected], requested);
    }

    [Fact]
    public void ReleasesBehaviorAfterDetached()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var request = new ValidationFocusRequest();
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
        var dispatcher = TestDispatcher.Install();
        var request = new ValidationFocusRequest();
        var reference = OpenAndClose(dispatcher, request);

        // Act
        Collect();

        // Assert
        Assert.False(reference.IsAlive);
        GC.KeepAlive(request);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference AttachAndDetach(ContentPage page, ValidationFocusRequest request)
    {
        var behavior = new ValidationFocusBehavior { Request = request };
        page.Behaviors.Add(behavior);
        page.Behaviors.Remove(behavior);
        return new WeakReference(behavior);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference OpenAndClose(TestDispatcher dispatcher, ValidationFocusRequest request)
    {
        var page = new ContentPage();
        page.Behaviors.Add(new ValidationFocusBehavior { Request = request });
        var window = new Window(page);
        request.FocusRequest();
        dispatcher.RunPending();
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
