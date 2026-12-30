namespace Smart.Maui.Interactivity;

using System.ComponentModel;

using Microsoft.Maui.Controls;

public sealed class CancelEventActionTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SetsCancel(bool cancel)
    {
        // Arrange
        var action = new CancelEventAction { Cancel = cancel };
        var args = new CancelEventArgs(!cancel);

        // Act
        action.Execute(new Button(), args);

        // Assert
        Assert.Equal(cancel, args.Cancel);
    }

    [Fact]
    public void IgnoresOtherParameter()
    {
        // Arrange
        var action = new CancelEventAction { Cancel = true };

        // Act
        var exception = Record.Exception(() => action.Execute(new Button(), EventArgs.Empty));

        // Assert
        Assert.Null(exception);
    }
}
