namespace Smart.Maui.Animations;

using Microsoft.Maui.Animations;
using Microsoft.Maui.Controls;

using Smart.Maui.Interactivity;

using MauiAnimation = Microsoft.Maui.Animations.Animation;

internal sealed class AnimationHost : IAnimationManager, ITicker, IServiceProvider, IMauiContext
{
    private readonly List<MauiAnimation> animations = [];

    private readonly TestDispatcher dispatcher = TestDispatcher.Install();

    public ITicker Ticker => this;

    public double SpeedModifier { get; set; } = 1;

    public bool AutoStartTicker { get; set; }

    public bool IsRunning { get; private set; }

    public bool SystemEnabled => true;

    public int MaxFps { get; set; } = 60;

    public Action? Fire { get; set; }

    public IServiceProvider Services => this;

    public IMauiHandlersFactory Handlers => throw new NotSupportedException();

    public T Attach<T>(T element)
        where T : VisualElement
    {
        element.Handler = new AnimationHandler(this);
        HandlerProperties.SetDisconnectPolicy(element, HandlerDisconnectPolicy.Manual);
        return element;
    }

    public void Advance(int milliseconds)
    {
        dispatcher.RunPending();
        foreach (var animation in animations.ToArray())
        {
            animation.Tick(milliseconds);
        }
    }

    public void Add(MauiAnimation animation) => animations.Add(animation);

    public void Remove(MauiAnimation animation) => animations.Remove(animation);

    public void Start() => IsRunning = true;

    public void Stop() => IsRunning = false;

    public object? GetService(Type serviceType) => serviceType == typeof(IAnimationManager) ? this : null;

    private sealed class AnimationHandler : IViewHandler
    {
        public AnimationHandler(IMauiContext context)
        {
            MauiContext = context;
        }

        public bool HasContainer { get; set; }

        public object? ContainerView => null;

        public IView? VirtualView { get; private set; }

        IElement? IElementHandler.VirtualView => VirtualView;

        public object PlatformView => this;

        public IMauiContext? MauiContext { get; private set; }

        public void SetMauiContext(IMauiContext mauiContext) => MauiContext = mauiContext;

        public void SetVirtualView(IElement view) => VirtualView = (IView)view;

        public void UpdateValue(string property)
        {
        }

        public void Invoke(string command, object? args = null)
        {
        }

        public void DisconnectHandler()
        {
        }

        public Size GetDesiredSize(double widthConstraint, double heightConstraint) => Size.Zero;

        public void PlatformArrange(Rect frame)
        {
        }
    }
}
