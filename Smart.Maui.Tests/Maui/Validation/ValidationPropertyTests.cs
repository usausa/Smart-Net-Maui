namespace Smart.Maui.Validation;

using Microsoft.Maui.Controls;

public sealed class ValidationPropertyTests
{
    [Fact]
    public void ClearErrorOnFocusAddsAndRemovesBehavior()
    {
        // Arrange
        var entry = new Entry();

        // Act
        ValidationProperty.SetClearErrorOnFocus(entry, true);
        var added = entry.Behaviors.ToArray();
        ValidationProperty.SetClearErrorOnFocus(entry, false);

        // Assert
        Assert.IsType<ClearErrorOnFocusBehavior>(Assert.Single(added));
        Assert.Empty(entry.Behaviors);
    }

    [Fact]
    public void ClearErrorOnFocusKeepsExistingBehavior()
    {
        // Arrange
        var entry = new Entry();
        var behavior = new ClearErrorOnFocusBehavior();
        entry.Behaviors.Add(behavior);

        // Act
        ValidationProperty.SetClearErrorOnFocus(entry, true);

        // Assert
        Assert.Same(behavior, Assert.Single(entry.Behaviors));
    }

    [Fact]
    public void ValidateOnUnfocusedAddsAndRemovesBehavior()
    {
        // Arrange
        var entry = new Entry();

        // Act
        ValidationProperty.SetValidateOnUnfocused(entry, true);
        var added = entry.Behaviors.ToArray();
        ValidationProperty.SetValidateOnUnfocused(entry, false);

        // Assert
        Assert.IsType<ValidateOnUnfocusedBehavior>(Assert.Single(added));
        Assert.Empty(entry.Behaviors);
    }

    [Fact]
    public void ValidateOnUnfocusedKeepsExistingBehavior()
    {
        // Arrange
        var entry = new Entry();
        var behavior = new ValidateOnUnfocusedBehavior();
        entry.Behaviors.Add(behavior);

        // Act
        ValidationProperty.SetValidateOnUnfocused(entry, true);

        // Assert
        Assert.Same(behavior, Assert.Single(entry.Behaviors));
    }

    [Fact]
    public void ValidateOnTextChangedAddsAndRemovesBehavior()
    {
        // Arrange
        var entry = new Entry();

        // Act
        ValidationProperty.SetValidateOnTextChanged(entry, true);
        var added = entry.Behaviors.ToArray();
        ValidationProperty.SetValidateOnTextChanged(entry, false);

        // Assert
        Assert.IsType<ValidateOnTextChangedBehavior>(Assert.Single(added));
        Assert.Empty(entry.Behaviors);
    }

    [Fact]
    public void ValidateOnTextChangedKeepsExistingBehavior()
    {
        // Arrange
        var entry = new Entry();
        var behavior = new ValidateOnTextChangedBehavior();
        entry.Behaviors.Add(behavior);

        // Act
        ValidationProperty.SetValidateOnTextChanged(entry, true);

        // Assert
        Assert.Same(behavior, Assert.Single(entry.Behaviors));
    }
}
