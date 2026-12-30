namespace Smart.Maui.Interactivity;

using System.Diagnostics.CodeAnalysis;
using System.Reflection;

using Smart.Maui.Internal;

[RequiresUnreferencedCode("Uses reflection to subscribe to events and invoke methods by name; metadata may be trimmed.")]
public sealed class CallMethodBehavior : BehaviorBase<BindableObject>
{
    public static readonly BindableProperty EventNameProperty = BindableProperty.Create(
        nameof(EventName),
        typeof(string),
        typeof(CallMethodBehavior),
        string.Empty,
        propertyChanged: HandleEventNamePropertyChanged);

    public static readonly BindableProperty TargetObjectProperty = BindableProperty.Create(
        nameof(TargetObject),
        typeof(object),
        typeof(CallMethodBehavior));

    public static readonly BindableProperty MethodNameProperty = BindableProperty.Create(
        nameof(MethodName),
        typeof(string),
        typeof(CallMethodBehavior),
        string.Empty);

    public static readonly BindableProperty MethodParameterProperty = BindableProperty.Create(
        nameof(MethodParameter),
        typeof(object),
        typeof(CallMethodBehavior));

    private static readonly MethodInfo OnEventMethod = typeof(CallMethodBehavior).GetTypeInfo().GetDeclaredMethod(nameof(OnEvent))!;

    private EventInfo? eventInfo;

    private Delegate? handler;

    private MethodInvoker? cachedInvoker;

    private string cachedMethodName = string.Empty;

    private Type? cachedType;

    private Type? cachedArgumentType;

    private bool cachedArgumentSpecified;

    private bool cachedHasParameter;

    public string EventName
    {
        get => (string)GetValue(EventNameProperty);
        set => SetValue(EventNameProperty, value);
    }

    public object? TargetObject
    {
        get => GetValue(TargetObjectProperty);
        set => SetValue(TargetObjectProperty, value);
    }

    public string MethodName
    {
        get => (string)GetValue(MethodNameProperty);
        set => SetValue(MethodNameProperty, value);
    }

    public object? MethodParameter
    {
        get => GetValue(MethodParameterProperty);
        set => SetValue(MethodParameterProperty, value);
    }

    protected override void OnAttachedTo(BindableObject bindable)
    {
        base.OnAttachedTo(bindable);

        AddEventHandler(EventName);
    }

    protected override void OnDetachingFrom(BindableObject bindable)
    {
        RemoveEventHandler();

        base.OnDetachingFrom(bindable);
    }

    private void AddEventHandler(string eventName)
    {
        if (String.IsNullOrEmpty(eventName))
        {
            return;
        }

        eventInfo = AssociatedObject!.GetType().GetRuntimeEvent(EventName);
        if (eventInfo is null)
        {
            throw new ArgumentException($"Event not found. type=[{AssociatedObject!.GetType()}], name=[{eventName}]", nameof(eventName));
        }

        handler = OnEventMethod.CreateDelegate(eventInfo.EventHandlerType!, this);
        eventInfo.AddEventHandler(AssociatedObject, handler);
    }

    private void RemoveEventHandler()
    {
        eventInfo?.RemoveEventHandler(AssociatedObject, handler);
        eventInfo = null;
        handler = null;
    }

    // ReSharper disable UnusedParameter.Local
    private void OnEvent(object sender, EventArgs e)
    {
        var target = TargetObject ?? BindingContext;
        var methodName = MethodName;
        if ((target is null) || String.IsNullOrEmpty(methodName))
        {
            return;
        }

        var argument = MethodParameter;
        var argumentSpecified = (argument is not null) || IsSet(MethodParameterProperty);
        var argumentType = argument?.GetType();
        if ((cachedInvoker is null) ||
            (cachedType != target.GetType()) ||
            (cachedMethodName != methodName) ||
            (cachedArgumentType != argumentType) ||
            (cachedArgumentSpecified != argumentSpecified))
        {
            var methodInfo = MethodHelper.FindMethod(target.GetType(), methodName, argumentType, argumentSpecified);
            if (methodInfo is null)
            {
                return;
            }

            cachedInvoker = MethodInvoker.Create(methodInfo);
            cachedMethodName = methodName;
            cachedType = target.GetType();
            cachedArgumentType = argumentType;
            cachedArgumentSpecified = argumentSpecified;
            cachedHasParameter = methodInfo.GetParameters().Length > 0;
        }

        if (cachedHasParameter)
        {
            cachedInvoker.Invoke(target, argument);
        }
        else
        {
            cachedInvoker.Invoke(target);
        }
    }
    // ReSharper restore UnusedParameter.Local

    private static void HandleEventNamePropertyChanged(BindableObject bindable, object? oldValue, object? newValue)
    {
        var behavior = (CallMethodBehavior)bindable;
        if (behavior.AssociatedObject is null)
        {
            return;
        }

        behavior.RemoveEventHandler();
        if (newValue is not null)
        {
            behavior.AddEventHandler((string)newValue);
        }
    }
}
