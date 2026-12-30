namespace Smart.Maui.Validation;

using Microsoft.Maui.Controls;

public sealed class ValidateOnUnfocusedBehaviorTests
{
    [Fact]
    public void ValidatesBindingContext()
    {
        // Arrange
        var validatable = new RecordingValidatable();
        var entry = new Entry { BindingContext = validatable };
        entry.Behaviors.Add(new ValidateOnUnfocusedBehavior { Key = "A" });

        // Act
        ((IView)entry).IsFocused = true;
        ((IView)entry).IsFocused = false;

        // Assert
        Assert.Equal(["A"], validatable.Names);
    }

    [Fact]
    public void ValidatesTarget()
    {
        // Arrange
        var validatable = new RecordingValidatable();
        var target = new RecordingValidatable();
        var entry = new Entry { BindingContext = validatable };
        entry.Behaviors.Add(new ValidateOnUnfocusedBehavior { Key = "A", Target = target });

        // Act
        ((IView)entry).IsFocused = true;
        ((IView)entry).IsFocused = false;

        // Assert
        Assert.Equal(["A"], target.Names);
        Assert.Empty(validatable.Names);
    }

    [Fact]
    public void UsesBehaviorKeyWhenKeyIsNotSet()
    {
        // Arrange
        var validatable = new RecordingValidatable();
        var entry = new Entry { BindingContext = validatable };
        Smart.Maui.Behavior.SetKey(entry, "B");
        entry.Behaviors.Add(new ValidateOnUnfocusedBehavior());

        // Act
        ((IView)entry).IsFocused = true;
        ((IView)entry).IsFocused = false;

        // Assert
        Assert.Equal(["B"], validatable.Names);
    }

    [Fact]
    public void IgnoresWhenKeyIsMissing()
    {
        // Arrange
        var validatable = new RecordingValidatable();
        var entry = new Entry { BindingContext = validatable };
        entry.Behaviors.Add(new ValidateOnUnfocusedBehavior());

        // Act
        ((IView)entry).IsFocused = true;
        ((IView)entry).IsFocused = false;

        // Assert
        Assert.Empty(validatable.Names);
    }

    [Fact]
    public void IgnoresAfterDetached()
    {
        // Arrange
        var validatable = new RecordingValidatable();
        var entry = new Entry { BindingContext = validatable };
        var behavior = new ValidateOnUnfocusedBehavior { Key = "A" };
        entry.Behaviors.Add(behavior);

        // Act
        entry.Behaviors.Remove(behavior);
        ((IView)entry).IsFocused = true;
        ((IView)entry).IsFocused = false;

        // Assert
        Assert.Empty(validatable.Names);
    }
}
