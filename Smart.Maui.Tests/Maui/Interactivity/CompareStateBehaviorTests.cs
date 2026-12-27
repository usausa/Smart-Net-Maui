namespace Smart.Maui.Interactivity;

using System.ComponentModel;

using Microsoft.Maui.Controls;

using Smart.Maui.Expressions;

public sealed class CompareStateBehaviorTests
{
    internal sealed class Model : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public string? Text
        {
            get;
            set
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Text)));
            }
        }
    }

    [Fact]
    public void AppliesStateWhenValueIsSetBeforeAttached()
    {
        // Arrange
        var element = CreateElement();
        var behavior = new CompareStateBehavior { Binding = "a", Parameter = "a", TrueState = "On", FalseState = "Off" };

        // Act
        Load(element, behavior);

        // Assert
        Assert.Equal("On", GetState(element));
    }

    [Fact]
    public void AppliesStateWhenBoundValueIsNull()
    {
        // Arrange
        var element = CreateElement();
        element.BindingContext = new Model();
        var behavior = new CompareStateBehavior { TrueState = "On", FalseState = "Off" };
        behavior.SetBinding(CompareStateBehavior.BindingProperty, static (Model x) => x.Text);

        // Act
        Load(element, behavior);

        // Assert
        Assert.Equal("On", GetState(element));
    }

    [Fact]
    public void AppliesStateWhenBoundValueIsNotNull()
    {
        // Arrange
        var element = CreateElement();
        element.BindingContext = new Model { Text = "a" };
        var behavior = new CompareStateBehavior { Parameter = "a", TrueState = "On", FalseState = "Off" };
        behavior.SetBinding(CompareStateBehavior.BindingProperty, static (Model x) => x.Text);

        // Act
        Load(element, behavior);

        // Assert
        Assert.Equal("On", GetState(element));
    }

    [Fact]
    public void AppliesStateWhenSourceIsBound()
    {
        // Arrange
        var element = CreateElement();
        var behavior = new CompareStateBehavior { Parameter = "a", TrueState = "On", FalseState = "Off" };
        behavior.SetBinding(CompareStateBehavior.BindingProperty, static (Model x) => x.Text, source: new Model { Text = "a" });

        // Act
        Load(element, behavior);

        // Assert
        Assert.Equal("On", GetState(element));
    }

    [Fact]
    public void AppliesStateWhenGroupsAreSetAfterAttached()
    {
        // Arrange
        var element = new Grid { BindingContext = new Model { Text = "a" } };
        var behavior = new CompareStateBehavior { Parameter = "a", TrueState = "On", FalseState = "Off" };
        behavior.SetBinding(CompareStateBehavior.BindingProperty, static (Model x) => x.Text);
        element.Behaviors.Add(behavior);
        SetGroups(element);

        // Act
        Load(element, null);

        // Assert
        Assert.Equal("On", GetState(element));
    }

    [Fact]
    public void AppliesStateWhenAttachedToLoadedElement()
    {
        // Arrange
        var element = CreateElement();
        Load(element, null);

        // Act
        element.Behaviors.Add(new CompareStateBehavior { Binding = "a", Parameter = "a", TrueState = "On", FalseState = "Off" });

        // Assert
        Assert.Equal("On", GetState(element));
    }

    [Fact]
    public void AppliesStateWhenBoundValueChanged()
    {
        // Arrange
        _ = TestDispatcher.Install();
        var element = CreateElement();
        var model = new Model { Text = "a" };
        element.BindingContext = model;
        var behavior = new CompareStateBehavior { Parameter = "a", TrueState = "On", FalseState = "Off" };
        behavior.SetBinding(CompareStateBehavior.BindingProperty, static (Model x) => x.Text);
        Load(element, behavior);

        // Act
        model.Text = "b";

        // Assert
        Assert.Equal("Off", GetState(element));
    }

    [Fact]
    public void AppliesStateWhenExpressionChanged()
    {
        // Arrange
        var element = CreateElement();
        var behavior = new CompareStateBehavior { Binding = "a", Parameter = "a", TrueState = "On", FalseState = "Off" };
        Load(element, behavior);

        // Act
        behavior.Expression = CompareExpressions.NotEqual;

        // Assert
        Assert.Equal("Off", GetState(element));
    }

    [Fact]
    public void AppliesStateWhenTrueStateChanged()
    {
        // Arrange
        var element = CreateElement();
        var behavior = new CompareStateBehavior { Binding = "a", Parameter = "a", TrueState = "On", FalseState = "Off" };
        Load(element, behavior);

        // Act
        behavior.TrueState = "Other";

        // Assert
        Assert.Equal("Other", GetState(element));
    }

    [Fact]
    public void AppliesStateWhenFalseStateChanged()
    {
        // Arrange
        var element = CreateElement();
        var behavior = new CompareStateBehavior { Binding = "a", Parameter = "b", TrueState = "On", FalseState = "Off" };
        Load(element, behavior);

        // Act
        behavior.FalseState = "Other";

        // Assert
        Assert.Equal("Other", GetState(element));
    }

    private static Grid CreateElement()
    {
        var element = new Grid();
        SetGroups(element);
        return element;
    }

    private static void SetGroups(Grid element) =>
        VisualStateManager.SetVisualStateGroups(element,
        [
            new VisualStateGroup
            {
                States =
                {
                    new VisualState { Name = "On" },
                    new VisualState { Name = "Off" },
                    new VisualState { Name = "Other" }
                }
            }
        ]);

    private static void Load(Grid element, CompareStateBehavior? behavior)
    {
        if (behavior is not null)
        {
            element.Behaviors.Add(behavior);
        }

        _ = new Window(new ContentPage { Content = element });
    }

    private static string? GetState(Grid element) => VisualStateManager.GetVisualStateGroups(element)[0].CurrentState?.Name;
}
