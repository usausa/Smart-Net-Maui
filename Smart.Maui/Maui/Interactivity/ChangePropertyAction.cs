namespace Smart.Maui.Interactivity;

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;

using Smart.Maui.Expressions;

[RequiresUnreferencedCode("Uses GetRuntimeProperty to find property by name; property metadata may be trimmed.")]
public sealed class ChangePropertyAction : BindableObject, IAction
{
    public static readonly BindableProperty TargetObjectProperty = BindableProperty.Create(
        nameof(TargetObject),
        typeof(object),
        typeof(ChangePropertyAction));

    public static readonly BindableProperty PropertyNameProperty = BindableProperty.Create(
        nameof(PropertyName),
        typeof(string),
        typeof(ChangePropertyAction),
        string.Empty);

    public static readonly BindableProperty ParameterProperty = BindableProperty.Create(
        nameof(Parameter),
        typeof(object),
        typeof(ChangePropertyAction));

    public static readonly BindableProperty ConverterProperty = BindableProperty.Create(
        nameof(Converter),
        typeof(IValueConverter),
        typeof(ChangePropertyAction));

    public static readonly BindableProperty ConverterParameterProperty = BindableProperty.Create(
        nameof(ConverterParameter),
        typeof(object),
        typeof(ChangePropertyAction));

    public object? TargetObject
    {
        get => GetValue(TargetObjectProperty);
        set => SetValue(TargetObjectProperty, value);
    }

    public string PropertyName
    {
        get => (string)GetValue(PropertyNameProperty);
        set => SetValue(PropertyNameProperty, value);
    }

    public object? Parameter
    {
        get => GetValue(ParameterProperty);
        set => SetValue(ParameterProperty, value);
    }

    public IValueConverter? Converter
    {
        get => (IValueConverter)GetValue(ConverterProperty);
        set => SetValue(ConverterProperty, value);
    }

    public object ConverterParameter
    {
        get => GetValue(ConverterParameterProperty);
        set => SetValue(ConverterParameterProperty, value);
    }

    private PropertyInfo? cachedProperty;

    private MethodInvoker? cachedSetter;

    private Type? cachedType;

    public void Execute(BindableObject associatedObject, object? parameter)
    {
        var target = TargetObject ?? associatedObject;
        var propertyName = PropertyName;
        if (String.IsNullOrEmpty(propertyName))
        {
            return;
        }

        if ((cachedProperty is null) ||
            (cachedType != target.GetType()) ||
            (cachedProperty.Name != propertyName))
        {
            cachedProperty = target.GetType().GetRuntimeProperty(propertyName);
            cachedType = target.GetType();
            if (cachedProperty is null)
            {
                return;
            }

            cachedSetter = cachedProperty.SetMethod is { } setter ? MethodInvoker.Create(setter) : null;
        }

        var value = Parameter;
        var converter = Converter;
        var propertyValue = (value is not null) || IsSet(ParameterProperty)
            ? value
            : converter is not null ? converter.Convert(parameter, typeof(object), ConverterParameter, CultureInfo.CurrentCulture) : parameter;
        propertyValue = ConvertValue(cachedProperty.PropertyType, propertyValue);
        if (cachedSetter is not null)
        {
            cachedSetter.Invoke(target, propertyValue);
        }
        else
        {
            cachedProperty.SetValue(target, propertyValue);
        }
    }

    private static object? ConvertValue(Type propertyType, object? value)
    {
        if (value is null)
        {
            return null;
        }

        var type = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
        if (type.IsInstanceOfType(value) || (type.IsEnum && (value is not string)))
        {
            return value;
        }

        return ConvertHelper.Convert(type, value) ?? value;
    }
}
