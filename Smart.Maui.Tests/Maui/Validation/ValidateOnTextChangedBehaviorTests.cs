namespace Smart.Maui.Validation;

using Microsoft.Maui.Controls;

using Smart.Maui.Interactivity;

public sealed class ValidateOnTextChangedBehaviorTests
{
    [Fact]
    public void ValidatesBindingContext()
    {
        // Arrange
        var validatable = new RecordingValidatable();
        var entry = new Entry { BindingContext = validatable };
        entry.Behaviors.Add(new ValidateOnTextChangedBehavior { Key = "A" });

        // Act
        entry.Text = "a";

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
        entry.Behaviors.Add(new ValidateOnTextChangedBehavior { Key = "A", Target = target });

        // Act
        entry.Text = "a";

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
        entry.Behaviors.Add(new ValidateOnTextChangedBehavior());

        // Act
        entry.Text = "a";

        // Assert
        Assert.Equal(["B"], validatable.Names);
    }

    [Fact]
    public void IgnoresWhenKeyIsMissing()
    {
        // Arrange
        var validatable = new RecordingValidatable();
        var entry = new Entry { BindingContext = validatable };
        entry.Behaviors.Add(new ValidateOnTextChangedBehavior());

        // Act
        entry.Text = "a";

        // Assert
        Assert.Empty(validatable.Names);
    }

    [Fact]
    public void IgnoresAfterDetached()
    {
        // Arrange
        var validatable = new RecordingValidatable();
        var entry = new Entry { BindingContext = validatable };
        var behavior = new ValidateOnTextChangedBehavior { Key = "A" };
        entry.Behaviors.Add(behavior);

        // Act
        entry.Behaviors.Remove(behavior);
        entry.Text = "a";

        // Assert
        Assert.Empty(validatable.Names);
    }

    [Fact]
    public void ValidatesOnceAfterDelay()
    {
        // Arrange
        var dispatcher = TestDispatcher.Install();
        var validatable = new RecordingValidatable();
        var entry = new Entry { BindingContext = validatable };
        entry.Behaviors.Add(new ValidateOnTextChangedBehavior { Key = "A", Delay = TimeSpan.FromMilliseconds(300) });

        // Act
        entry.Text = "a";
        entry.Text = "ab";
        var before = validatable.Names.Count;
        var timer = Assert.Single(dispatcher.Timers);
        timer.Fire();

        // Assert
        Assert.Equal(0, before);
        Assert.Equal(TimeSpan.FromMilliseconds(300), timer.Interval);
        Assert.False(timer.IsRunning);
        Assert.Equal(["A"], validatable.Names);
    }

    [Fact]
    public void IgnoresPendingValidationAfterDetached()
    {
        // Arrange
        var dispatcher = TestDispatcher.Install();
        var validatable = new RecordingValidatable();
        var entry = new Entry { BindingContext = validatable };
        var behavior = new ValidateOnTextChangedBehavior { Key = "A", Delay = TimeSpan.FromMilliseconds(300) };
        entry.Behaviors.Add(behavior);
        entry.Text = "a";

        // Act
        entry.Behaviors.Remove(behavior);
        var timer = Assert.Single(dispatcher.Timers);
        timer.Fire();

        // Assert
        Assert.False(timer.IsRunning);
        Assert.Empty(validatable.Names);
    }
}
