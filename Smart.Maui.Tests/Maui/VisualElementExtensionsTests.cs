namespace Smart.Maui;

using Microsoft.Maui.Controls;

public sealed class VisualElementExtensionsTests
{
    [Fact]
    public void ReturnsTrueWhenEveryAncestorIsEnabledAndVisible()
    {
        // Arrange
        var label = new Label();
        _ = new ContentPage { Content = new Grid { Children = { label } } };

        // Act & Assert
        Assert.True(label.IsEnabledInTree());
        Assert.True(label.IsVisibleInTree());
    }

    [Fact]
    public void ReturnsTrueWhenDetached()
    {
        // Arrange
        var label = new Label();

        // Act & Assert
        Assert.True(label.IsEnabledInTree());
        Assert.True(label.IsVisibleInTree());
    }

    [Fact]
    public void ReturnsTrueWhenShownInWindow()
    {
        // Arrange
        var label = new Label();
        _ = new Window(new NavigationPage(new ContentPage { Content = new Grid { Children = { label } } }));

        // Act & Assert
        Assert.True(label.IsEnabledInTree());
        Assert.True(label.IsVisibleInTree());
    }

    [Fact]
    public void ReturnsFalseWhenOwnStateIsOff()
    {
        // Arrange
        var label = new Label { IsEnabled = false, IsVisible = false };
        _ = new ContentPage { Content = new Grid { Children = { label } } };

        // Act & Assert
        Assert.False(label.IsEnabledInTree());
        Assert.False(label.IsVisibleInTree());
    }

    [Fact]
    public void ReturnsFalseWhenAncestorIsDisabled()
    {
        // Arrange
        var label = new Label();
        var grid = new Grid { Children = { label }, IsEnabled = false };
        _ = new ContentPage { Content = new Grid { Children = { grid } } };

        // Act & Assert
        Assert.False(label.IsEnabledInTree());
        Assert.True(label.IsVisibleInTree());
    }

    [Fact]
    public void ReturnsFalseWhenAncestorIsHidden()
    {
        // Arrange
        var label = new Label();
        var grid = new Grid { Children = { label }, IsVisible = false };
        _ = new ContentPage { Content = new Grid { Children = { grid } } };

        // Act & Assert
        Assert.True(label.IsEnabledInTree());
        Assert.False(label.IsVisibleInTree());
    }

    [Fact]
    public void LooksBeyondAncestorThatIsNotVisualElement()
    {
        // Arrange
        var label = new Label();
        var content = new ShellContent { Content = new ContentPage { Content = label } };
        var shell = new Shell { Items = { content } };

        // Act
        var before = label.IsEnabledInTree() && label.IsVisibleInTree();
        shell.IsEnabled = false;
        shell.IsVisible = false;

        // Assert
        Assert.True(before);
        Assert.False(label.IsEnabledInTree());
        Assert.False(label.IsVisibleInTree());
    }
}
