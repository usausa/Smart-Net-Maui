namespace Smart.Maui.Data;

using System.Globalization;

using Smart.Maui.Internal;

public sealed class AllConverter : IMultiValueConverter
{
    private static readonly object BoxedTrue = true;
    private static readonly object BoxedFalse = false;

    public bool Invert { get; set; }

    public object Convert(object?[] values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Contains(BindableProperty.UnsetValue))
        {
            return BindableProperty.UnsetValue;
        }

        foreach (var value in values)
        {
            if (!BooleanHelper.TryConvert(value, culture, out var result))
            {
                return BindableProperty.UnsetValue;
            }

            if (!result)
            {
                return Invert ? BoxedTrue : BoxedFalse;
            }
        }

        return Invert ? BoxedFalse : BoxedTrue;
    }

    public object?[] ConvertBack(object? value, Type[] targetTypes, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
