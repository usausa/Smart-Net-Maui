namespace Smart.Maui.Data;

using System.Globalization;

#pragma warning disable IDE0032
public sealed class ColorBlendConverter : IValueConverter
{
    private double ratio;

    public Color Color { get; set; } = Colors.Transparent;

    public double Ratio
    {
        get => ratio;
        set
        {
            if ((value < 0d) || (value > 1d))
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }

            ratio = value;
        }
    }

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not Color color)
        {
            return null;
        }

        var amount = (float)ratio;
        var r = (color.Red * (1f - amount)) + (Color.Red * amount);
        var g = (color.Green * (1f - amount)) + (Color.Green * amount);
        var b = (color.Blue * (1f - amount)) + (Color.Blue * amount);
        var a = (color.Alpha * (1f - amount)) + (Color.Alpha * amount);
        return new Color(r, g, b, a);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
