namespace Smart.Maui.Interactivity;

using Microsoft.Maui.Controls;
using Microsoft.Maui.Handlers;

public sealed class SetFocusActionTests
{
    private static Entry Track(List<bool> results) => new() { Handler = new FocusRecorder(results) };

    [Fact]
    public void FocusesAssociatedElement()
    {
        // Arrange
        var dispatcher = TestDispatcher.Install();
        var results = new List<bool>();
        var entry = Track(results);
        var action = new SetFocusAction();

        // Act
        action.Execute(entry, null);
        dispatcher.RunPending();

        // Assert
        Assert.Equal([true], results);
    }

    [Fact]
    public void FocusesTargetObject()
    {
        // Arrange
        var dispatcher = TestDispatcher.Install();
        var results = new List<bool>();
        var action = new SetFocusAction { TargetObject = Track(results) };

        // Act
        action.Execute(new Label(), null);
        dispatcher.RunPending();

        // Assert
        Assert.Equal([true], results);
    }

    [Fact]
    public void FocusesElementShownAfterExecute()
    {
        // Arrange
        var dispatcher = TestDispatcher.Install();
        var results = new List<bool>();
        var entry = Track(results);
        entry.IsVisible = false;
        var action = new SetFocusAction { TargetObject = entry };

        // Act
        action.Execute(new Label(), null);
        entry.IsVisible = true;
        dispatcher.RunPending();

        // Assert
        Assert.Equal([false, true], results);
    }

    [Fact]
    public void FocusesElementEnabledAfterExecute()
    {
        // Arrange
        var dispatcher = TestDispatcher.Install();
        var results = new List<bool>();
        var entry = Track(results);
        entry.IsEnabled = false;
        var action = new SetFocusAction { TargetObject = entry };

        // Act
        action.Execute(new Label(), null);
        entry.IsEnabled = true;
        dispatcher.RunPending();

        // Assert
        Assert.Equal([false, true], results);
    }

    private sealed class FocusRecorder(List<bool> results)
        : ViewHandler<IView, object>(ViewMapper, new CommandMapper<IView, FocusRecorder>(ViewCommandMapper)
        {
            [nameof(IView.Focus)] = (_, view, args) =>
            {
                var focusable = view.IsEnabled && (view.Visibility == Visibility.Visible);
                results.Add(focusable);
                if (args is FocusRequest request)
                {
                    request.TrySetResult(focusable);
                }
            }
        })
    {
        protected override object CreatePlatformView() => new();
    }
}
