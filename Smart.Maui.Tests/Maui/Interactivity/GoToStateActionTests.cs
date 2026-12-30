namespace Smart.Maui.Interactivity;

using Microsoft.Maui.Controls;

public sealed class GoToStateActionTests
{
    private static Grid CreateElement()
    {
        var element = new Grid();
        VisualStateManager.SetVisualStateGroups(element,
        [
            new VisualStateGroup
            {
                States =
                {
                    new VisualState { Name = "On" },
                    new VisualState { Name = "Off" }
                }
            }
        ]);
        VisualStateManager.GoToState(element, "Off");
        return element;
    }

    private static string? GetState(Grid element) => VisualStateManager.GetVisualStateGroups(element)[0].CurrentState?.Name;

    [Fact]
    public void ChangesStateOfAssociatedObjectWhenTargetObjectIsNotSet()
    {
        // Arrange
        var element = CreateElement();
        var action = new GoToStateAction { StateName = "On" };

        // Act
        action.Execute(element, null);

        // Assert
        Assert.Equal("On", GetState(element));
    }

    [Fact]
    public void ChangesStateOfTargetObject()
    {
        // Arrange
        var element = CreateElement();
        var target = CreateElement();
        var action = new GoToStateAction { StateName = "On", TargetObject = target };

        // Act
        action.Execute(element, null);

        // Assert
        Assert.Equal("Off", GetState(element));
        Assert.Equal("On", GetState(target));
    }

    [Fact]
    public void IgnoresEmptyStateName()
    {
        // Arrange
        var element = CreateElement();
        var action = new GoToStateAction();

        // Act
        action.Execute(element, null);

        // Assert
        Assert.Equal("Off", GetState(element));
    }
}
