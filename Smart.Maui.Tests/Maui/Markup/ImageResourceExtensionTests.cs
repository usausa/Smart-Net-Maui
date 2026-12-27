namespace Smart.Maui.Markup;

using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;

public sealed class ImageResourceExtensionTests
{
    private static readonly string ResourceName = typeof(ContentPage).Assembly.GetManifestResourceNames()[0];

    private sealed class TestApplication : Application;

    private sealed class RootObjectProvider : IServiceProvider, IRootObjectProvider
    {
        public object RootObject { get; } = new ContentPage();

        public object? GetService(Type serviceType) => serviceType == typeof(IRootObjectProvider) ? this : null;
    }

    private sealed class EmptyServiceProvider : IServiceProvider
    {
        public object? GetService(Type serviceType) => null;
    }

    private static async Task<bool> ExistsAsync(object? source)
    {
        return await Assert.IsType<StreamImageSource>(source).Stream(TestContext.Current.CancellationToken).ConfigureAwait(true) is not null;
    }

    [Fact]
    public async Task FindsResourceInAssemblyOfRootObject()
    {
        // Arrange
        Application.Current = new TestApplication();
        var extension = new ImageResourceExtension { Source = ResourceName };

        // Act
        var source = extension.ProvideValue(new RootObjectProvider());

        // Assert
        Assert.True(await ExistsAsync(source));
    }

    [Fact]
    public async Task FindsResourceInAssemblyOfApplicationWithoutRootObject()
    {
        // Arrange
        Application.Current = new Application();
        var extension = new ImageResourceExtension { Source = ResourceName };

        // Act
        var source = extension.ProvideValue(new EmptyServiceProvider());

        // Assert
        Assert.True(await ExistsAsync(source));
    }

    [Fact]
    public void ReturnsNullWithoutSource()
    {
        // Arrange
        var extension = new ImageResourceExtension();

        // Act
        var source = extension.ProvideValue(new RootObjectProvider());

        // Assert
        Assert.Null(source);
    }
}
