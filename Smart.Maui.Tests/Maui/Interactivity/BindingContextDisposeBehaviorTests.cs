namespace Smart.Maui.Interactivity;

using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

public sealed class BindingContextDisposeBehaviorTests
{
    [Fact]
    public async Task DisposesBindingContextWhenPopped()
    {
        // Arrange
        var disposed = new List<string>();
        var navigation = CreateNavigationPage(disposed, new BindingContextDisposeBehavior());
        await navigation.PushAsync(CreatePage(disposed, "first"), false);
        await navigation.PushAsync(CreatePage(disposed, "second"), false);

        // Act
        await navigation.PopAsync(false);

        // Assert
        Assert.Equal(["second"], disposed);
    }

    [Fact]
    public async Task DisposesBindingContextsFromTopWhenPoppedToRoot()
    {
        // Arrange
        var disposed = new List<string>();
        var navigation = CreateNavigationPage(disposed, new BindingContextDisposeBehavior());
        await navigation.PushAsync(CreatePage(disposed, "first"), false);
        await navigation.PushAsync(CreatePage(disposed, "second"), false);
        await navigation.PushAsync(CreatePage(disposed, "third"), false);

        // Act
        await navigation.PopToRootAsync(false);

        // Assert
        Assert.Equal(["third", "second", "first"], disposed);
    }

    [Fact]
    public async Task IgnoresPopAfterDetached()
    {
        // Arrange
        var disposed = new List<string>();
        var behavior = new BindingContextDisposeBehavior();
        var navigation = CreateNavigationPage(disposed, behavior);
        await navigation.PushAsync(CreatePage(disposed, "first"), false);
        await navigation.PushAsync(CreatePage(disposed, "second"), false);
        await navigation.PushAsync(CreatePage(disposed, "third"), false);
        navigation.Behaviors.Remove(behavior);

        // Act
        await navigation.PopAsync(false);
        await navigation.PopToRootAsync(false);

        // Assert
        Assert.Empty(disposed);
    }

    private static NavigationPage CreateNavigationPage(List<string> disposed, BindingContextDisposeBehavior behavior)
    {
        _ = TestDispatcher.Install();
        var navigation = new NavigationPage(CreatePage(disposed, "root"));
        navigation.Behaviors.Add(behavior);
        _ = new Window(navigation);
        navigation.Handler = new NavigationHandler();
        return navigation;
    }

    private static ContentPage CreatePage(List<string> disposed, string name) =>
        new() { BindingContext = new DisposableContext(disposed, name) };

    private sealed class DisposableContext : IDisposable
    {
        private readonly List<string> disposed;

        private readonly string name;

        public DisposableContext(List<string> disposed, string name)
        {
            this.disposed = disposed;
            this.name = name;
        }

        public void Dispose() => disposed.Add(name);
    }

    private sealed class NavigationHandler : IViewHandler
    {
        public bool HasContainer { get; set; }

        public object? ContainerView => null;

        public IView? VirtualView { get; private set; }

        IElement? IElementHandler.VirtualView => VirtualView;

        public object? PlatformView => null;

        public IMauiContext? MauiContext => null;

        public Size GetDesiredSize(double widthConstraint, double heightConstraint) => Size.Zero;

        public void PlatformArrange(Rect frame)
        {
        }

        public void SetMauiContext(IMauiContext mauiContext)
        {
        }

        public void SetVirtualView(IElement view) => VirtualView = (IView)view;

        public void UpdateValue(string property)
        {
        }

        public void Invoke(string command, object? args)
        {
            if (args is NavigationRequest request)
            {
                ((IStackNavigation)VirtualView!).NavigationFinished(request.NavigationStack);
            }
        }

        public void DisconnectHandler()
        {
        }
    }
}
