namespace Smart.Maui.Data;

using System.Globalization;

public sealed class AnyConverterTests
{
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    [Fact]
    public void AnyTrueReturnsTrue()
    {
        // Arrange
        var converter = new AnyConverter();

        // Act
        var result = converter.Convert([false, true, false], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(true, result);
    }

    [Fact]
    public void AllFalseReturnsFalse()
    {
        // Arrange
        var converter = new AnyConverter();

        // Act
        var result = converter.Convert([false, false], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(false, result);
    }

    [Fact]
    public void EmptyArrayReturnsFalse()
    {
        // Arrange
        var converter = new AnyConverter();

        // Act
        var result = converter.Convert([], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(false, result);
    }

    [Fact]
    public void NullValueTreatedAsFalse()
    {
        // Arrange
        var converter = new AnyConverter();

        // Act
        var result = converter.Convert([null, null], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(false, result);
    }

    [Fact]
    public void InvertAnyTrueReturnsFalse()
    {
        // Arrange
        var converter = new AnyConverter { Invert = true };

        // Act
        var result = converter.Convert([false, true], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(false, result);
    }

    [Fact]
    public void InvertAllFalseReturnsTrue()
    {
        // Arrange
        var converter = new AnyConverter { Invert = true };

        // Act
        var result = converter.Convert([false, false], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(true, result);
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(0, false)]
    [InlineData(0.5, true)]
    [InlineData("true", true)]
    [InlineData("False", false)]
    [InlineData(DayOfWeek.Monday, true)]
    [InlineData(null, false)]
    public void ConvertsValueToBoolean(object? value, bool expected)
    {
        // Arrange
        var converter = new AnyConverter();

        // Act
        var result = converter.Convert([false, value], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void InvalidValueReturnsUnsetValue()
    {
        // Arrange
        var converter = new AnyConverter();

        // Act & Assert
        foreach (var value in new[] { "abc", string.Empty, 'A', DateTime.Today, DBNull.Value, new object() })
        {
            Assert.Equal(BindableProperty.UnsetValue, converter.Convert([false, value], typeof(bool), null, Culture));
            Assert.Equal(true, converter.Convert([true, value], typeof(bool), null, Culture));
        }
    }

    [Fact]
    public void UnsetValueReturnsUnsetValue()
    {
        // Arrange
        var converter = new AnyConverter();

        // Act
        var result = converter.Convert([false, BindableProperty.UnsetValue], typeof(bool), null, Culture);

        // Assert
        Assert.Equal(BindableProperty.UnsetValue, result);
    }

    [Fact]
    public void ConvertBackThrows()
    {
        // Arrange
        var converter = new AnyConverter();

        // Act & Assert
        Assert.Throws<NotSupportedException>(() =>
            converter.ConvertBack(true, [], null, Culture));
    }
}
