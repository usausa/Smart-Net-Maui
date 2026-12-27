namespace Smart.Maui.Validation;

using Microsoft.Maui.Controls;

using Smart.Mvvm.ViewModels;

public sealed class ClearErrorOnFocusBehaviorTests
{
    private sealed class TestViewModel : ViewModelBase;

    [Fact]
    public void ClearsErrorOfViewModel()
    {
        // Arrange
        using var viewModel = new TestViewModel();
        viewModel.Errors.AddError("A", "error");
        viewModel.Errors.AddError("B", "error");
        var entry = new Entry { BindingContext = viewModel };
        entry.Behaviors.Add(new ClearErrorOnFocusBehavior { Key = "A" });

        // Act
        ((IView)entry).IsFocused = true;

        // Assert
        Assert.False(viewModel.Errors.Contains("A"));
        Assert.True(viewModel.Errors.Contains("B"));
    }

    [Fact]
    public void ClearsErrorOfTarget()
    {
        // Arrange
        using var viewModel = new TestViewModel();
        viewModel.Errors.AddError("A", "error");
        using var errors = new ErrorInfo();
        errors.AddError("A", "error");
        var entry = new Entry { BindingContext = viewModel };
        entry.Behaviors.Add(new ClearErrorOnFocusBehavior { Key = "A", Target = errors });

        // Act
        ((IView)entry).IsFocused = true;

        // Assert
        Assert.False(errors.Contains("A"));
        Assert.True(viewModel.Errors.Contains("A"));
    }
}
