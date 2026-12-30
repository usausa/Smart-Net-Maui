namespace Smart.Maui.Interactivity;

using Microsoft.Maui.Controls;

public sealed class TapActionBehaviorTests
{
    private sealed class RecordAction : BindableObject, IAction
    {
        public List<(BindableObject AssociatedObject, object? Parameter)> Calls { get; } = [];

        public void Execute(BindableObject associatedObject, object? parameter) => Calls.Add((associatedObject, parameter));
    }

    [Fact]
    public void ExecutesActionsWhenTapped()
    {
        // Arrange
        var label = new Label();
        var action = new RecordAction();
        label.Behaviors.Add(new TapActionBehavior { Parameter = "parameter", Actions = { action } });

        // Act
        Assert.IsType<TapGestureRecognizer>(Assert.Single(label.GestureRecognizers)).SendTapped(label);

        // Assert
        Assert.Equal([(label, "parameter")], action.Calls);
    }

    [Fact]
    public void RemovesGestureWhenDetached()
    {
        // Arrange
        var label = new Label();
        var action = new RecordAction();
        var behavior = new TapActionBehavior { Actions = { action } };
        label.Behaviors.Add(behavior);
        var gesture = Assert.IsType<TapGestureRecognizer>(Assert.Single(label.GestureRecognizers));

        // Act
        label.Behaviors.Remove(behavior);
        gesture.SendTapped(label);

        // Assert
        Assert.Empty(label.GestureRecognizers);
        Assert.Empty(action.Calls);
    }
}
