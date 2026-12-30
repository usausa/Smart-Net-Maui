namespace Smart.Maui.Interactivity;

using Microsoft.Maui.Controls;

using Smart.Maui.Animations;

public sealed class PressEffectBehaviorTests
{
    private static PressEffectBehavior CreateBehavior() =>
        new() { PressedScale = 0.5, PressedOpacity = 0.4, PressedDuration = 50, ReleasedDuration = 100 };

    [Fact]
    public void ChangesScaleAndOpacityWhenPressed()
    {
        // Arrange
        var host = new AnimationHost();
        var button = host.Attach(new Button());
        button.Behaviors.Add(CreateBehavior());

        // Act
        ((IButtonController)button).SendPressed();
        host.Advance(50);

        // Assert
        Assert.Equal(0.5, button.Scale, 5);
        Assert.Equal(0.4, button.Opacity, 5);
    }

    [Fact]
    public void RestoresScaleAndOpacityWhenReleased()
    {
        // Arrange
        var host = new AnimationHost();
        var button = host.Attach(new ImageButton());
        button.Behaviors.Add(CreateBehavior());
        ((IButtonController)button).SendPressed();
        host.Advance(50);

        // Act
        ((IButtonController)button).SendReleased();
        host.Advance(100);

        // Assert
        Assert.Equal(1, button.Scale, 5);
        Assert.Equal(1, button.Opacity, 5);
    }

    [Fact]
    public void IgnoresAfterDetached()
    {
        // Arrange
        var host = new AnimationHost();
        var button = host.Attach(new Button());
        var behavior = CreateBehavior();
        button.Behaviors.Add(behavior);

        // Act
        button.Behaviors.Remove(behavior);
        ((IButtonController)button).SendPressed();
        host.Advance(50);

        // Assert
        Assert.Equal(1, button.Scale, 5);
        Assert.Equal(1, button.Opacity, 5);
    }
}
