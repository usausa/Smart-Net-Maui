namespace Smart.Maui.Interactivity;

using Microsoft.Maui.Controls;

public sealed class ActionBehaviorBaseTests
{
    private sealed class InvokeBehavior : ActionBehaviorBase<BindableObject>
    {
        public void Invoke(object? parameter) => InvokeActions(parameter);
    }

    private sealed class RecordAction(List<(IAction Action, BindableObject AssociatedObject, object? Parameter)> calls) : BindableObject, IAction
    {
        public void Execute(BindableObject associatedObject, object? parameter) => calls.Add((this, associatedObject, parameter));
    }

    private sealed class EmptyAction : IAction
    {
        public void Execute(BindableObject associatedObject, object? parameter)
        {
        }
    }

    [Fact]
    public void ExecutesActionsInOrder()
    {
        // Arrange
        var calls = new List<(IAction Action, BindableObject AssociatedObject, object? Parameter)>();
        var first = new RecordAction(calls);
        var second = new RecordAction(calls);
        var behavior = new InvokeBehavior { Actions = { first, second } };
        var element = new Border();
        element.Behaviors.Add(behavior);

        // Act
        behavior.Invoke("parameter");

        // Assert
        Assert.Equal([(first, element, "parameter"), (second, element, "parameter")], calls);
    }

    [Fact]
    public void ExecutesActionsWithoutAllocation()
    {
        // Arrange
        var behavior = new InvokeBehavior { Actions = { new EmptyAction(), new EmptyAction() } };
        new Border().Behaviors.Add(behavior);
        behavior.Invoke(null);

        // Act
        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 100; i++)
        {
            behavior.Invoke(null);
        }

        // Assert
        Assert.InRange(GC.GetAllocatedBytesForCurrentThread() - before, 0, 99);
    }

    [Fact]
    public void PassesBindingContextToActions()
    {
        // Arrange
        var first = new RecordAction([]);
        var second = new RecordAction([]);
        var element = new Border();
        element.Behaviors.Add(new InvokeBehavior { Actions = { first, new EmptyAction(), second } });
        var context = new object();

        // Act
        element.BindingContext = context;

        // Assert
        Assert.Same(context, first.BindingContext);
        Assert.Same(context, second.BindingContext);
    }
}
