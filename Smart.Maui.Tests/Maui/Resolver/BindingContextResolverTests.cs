namespace Smart.Maui.Resolver;

using Microsoft.Maui.Controls;

using Smart.Mvvm.Resolver;

public sealed class BindingContextResolverTests : IDisposable
{
    private readonly IServiceProvider original = ResolveProvider.Default.Provider;

    public void Dispose() => ResolveProvider.Default.Provider = original;

    private sealed class StubProvider : IServiceProvider
    {
        private readonly Dictionary<Type, object> services;

        public StubProvider(params object[] services)
        {
            this.services = services.ToDictionary(static x => x.GetType());
        }

        public object? GetService(Type serviceType) => services.GetValueOrDefault(serviceType);
    }

    private sealed class FirstService : IDisposable
    {
        public bool Disposed { get; private set; }

        public void Dispose() => Disposed = true;
    }

    private sealed class SecondService;

    [Fact]
    public void SetsResolvedInstanceToBindingContext()
    {
        // Arrange
        var service = new FirstService();
        ResolveProvider.Default.Provider = new StubProvider(service);
        var element = new Border();

        // Act
        BindingContextResolver.SetType(element, typeof(FirstService));

        // Assert
        Assert.Same(service, element.BindingContext);
        Assert.Equal(typeof(FirstService), BindingContextResolver.GetType(element));
    }

    [Fact]
    public void DisposesPreviousInstanceWhenTypeChanges()
    {
        // Arrange
        var first = new FirstService();
        var second = new SecondService();
        ResolveProvider.Default.Provider = new StubProvider(first, second);
        var element = new Border();
        BindingContextResolver.SetType(element, typeof(FirstService));

        // Act
        BindingContextResolver.SetType(element, typeof(SecondService));

        // Assert
        Assert.Same(second, element.BindingContext);
        Assert.True(first.Disposed);
    }

    [Fact]
    public void KeepsPreviousInstanceWhenDisposeOnChangedIsFalse()
    {
        // Arrange
        var first = new FirstService();
        var second = new SecondService();
        ResolveProvider.Default.Provider = new StubProvider(first, second);
        var element = new Border();
        BindingContextResolver.SetDisposeOnChanged(element, false);
        BindingContextResolver.SetType(element, typeof(FirstService));

        // Act
        BindingContextResolver.SetType(element, typeof(SecondService));

        // Assert
        Assert.Same(second, element.BindingContext);
        Assert.False(first.Disposed);
    }

    [Fact]
    public void ClearsBindingContextWhenTypeIsCleared()
    {
        // Arrange
        var first = new FirstService();
        ResolveProvider.Default.Provider = new StubProvider(first);
        var element = new Border();
        BindingContextResolver.SetType(element, typeof(FirstService));

        // Act
        element.ClearValue(BindingContextResolver.TypeProperty);

        // Assert
        Assert.Null(element.BindingContext);
        Assert.True(first.Disposed);
    }
}
