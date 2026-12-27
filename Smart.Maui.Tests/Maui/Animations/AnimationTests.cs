namespace Smart.Maui.Animations;

using Microsoft.Maui.Controls;

public sealed class AnimationTests
{
    private static readonly Easing Half = new(static x => x < 1 ? x / 2 : 1);

    // ------------------------------------------------------------
    // Color
    // ------------------------------------------------------------

    [Fact]
    public void ColorAnimationStartsFromTransparentWhenBackgroundColorIsNotSet()
    {
        // Arrange
        var host = new AnimationHost();
        var element = host.Attach(new BoxView());
        var animation = new ColorAnimation { Target = element, ToColor = Colors.Red, Duration = 100 };

        // Act
        var task = animation.Begin();
        host.Advance(50);
        var middle = element.BackgroundColor;
        host.Advance(50);

        // Assert
        Assert.Equal(new Color(1, 0, 0, 0.5f), middle);
        Assert.Equal(Colors.Red, element.BackgroundColor);
        Assert.True(task.IsCompletedSuccessfully);
    }

    [Fact]
    public void ColorAnimationUsesEasing()
    {
        // Arrange
        var host = new AnimationHost();
        var element = host.Attach(new BoxView { BackgroundColor = Colors.Black });
        var animation = new ColorAnimation { Target = element, ToColor = Colors.Red, Duration = 100, Easing = Half };

        // Act
        _ = animation.Begin();
        host.Advance(50);

        // Assert
        Assert.Equal(new Color(0.25f, 0, 0), element.BackgroundColor);
    }

    // ------------------------------------------------------------
    // Fade
    // ------------------------------------------------------------

    [Fact]
    public void FadeInUsesEasing()
    {
        // Arrange
        var host = new AnimationHost();
        var element = host.Attach(new BoxView());
        var animation = new FadeInAnimation { Target = element, Duration = 100, Easing = Half };

        // Act
        _ = animation.Begin();
        host.Advance(0);
        host.Advance(50);

        // Assert
        Assert.Equal(0.25, element.Opacity, 5);
        Assert.Equal(37.5, element.TranslationY, 5);
    }

    [Fact]
    public void FadeOutUsesEasing()
    {
        // Arrange
        var host = new AnimationHost();
        var element = host.Attach(new BoxView());
        var animation = new FadeOutAnimation { Target = element, Duration = 100, Easing = Half };

        // Act
        _ = animation.Begin();
        host.Advance(0);
        host.Advance(50);

        // Assert
        Assert.Equal(0.75, element.Opacity, 5);
        Assert.Equal(12.5, element.TranslationY, 5);
    }

    [Fact]
    public void FadeInUsesCubicOutByDefault()
    {
        // Arrange
        var host = new AnimationHost();
        var element = host.Attach(new BoxView());
        var animation = new FadeInAnimation { Target = element, Duration = 100 };

        // Act
        _ = animation.Begin();
        host.Advance(0);
        host.Advance(50);

        // Assert
        Assert.Equal(0.875, element.Opacity, 5);
    }

    [Fact]
    public void FadeOutUsesCubicInByDefault()
    {
        // Arrange
        var host = new AnimationHost();
        var element = host.Attach(new BoxView());
        var animation = new FadeOutAnimation { Target = element, Duration = 100 };

        // Act
        _ = animation.Begin();
        host.Advance(0);
        host.Advance(50);

        // Assert
        Assert.Equal(0.875, element.Opacity, 5);
        Assert.Equal(6.25, element.TranslationY, 5);
    }

    [Fact]
    public void FadeOutAndFadeInReturnToOriginalPosition()
    {
        // Arrange
        var host = new AnimationHost();
        var element = host.Attach(new BoxView { TranslationY = 10 });
        var fadeOut = new FadeOutAnimation { Target = element, Duration = 100 };
        var fadeIn = new FadeInAnimation { Target = element, Duration = 100 };

        // Act
        _ = fadeOut.Begin();
        host.Advance(0);
        host.Advance(100);
        var hidden = element.Opacity;
        _ = fadeIn.Begin();
        host.Advance(0);
        host.Advance(100);

        // Assert
        Assert.Equal(0, hidden);
        Assert.Equal(1, element.Opacity);
        Assert.Equal(10, element.TranslationY);
    }

    [Fact]
    public void FadeInDuringFadeOutReturnsToOriginalPosition()
    {
        // Arrange
        var host = new AnimationHost();
        var element = host.Attach(new BoxView { TranslationY = 10 });
        var fadeOut = new FadeOutAnimation { Target = element, Duration = 100 };
        var fadeIn = new FadeInAnimation { Target = element, Duration = 100 };

        // Act
        _ = fadeOut.Begin();
        host.Advance(0);
        host.Advance(50);
        _ = fadeIn.Begin();
        host.Advance(0);
        host.Advance(100);

        // Assert
        Assert.Equal(1, element.Opacity);
        Assert.Equal(10, element.TranslationY);
    }

    // ------------------------------------------------------------
    // Target
    // ------------------------------------------------------------

    [Fact]
    public void ActionAnimatesEachElementWhenAnimationIsShared()
    {
        // Arrange
        var host = new AnimationHost();
        var first = host.Attach(new BoxView());
        var second = host.Attach(new BoxView());
        var action = new BeginAnimationAction { Animation = new ColorAnimation { ToColor = Colors.Red, Duration = 100 } };

        // Act
        action.Execute(first, null);
        action.Execute(second, null);
        host.Advance(100);

        // Assert
        Assert.Equal(Colors.Red, first.BackgroundColor);
        Assert.Equal(Colors.Red, second.BackgroundColor);
    }

    [Fact]
    public void BehaviorAnimatesEachElementWhenAnimationIsShared()
    {
        // Arrange
        var host = new AnimationHost();
        var first = host.Attach(new BoxView());
        var second = host.Attach(new BoxView());
        var animation = new ColorAnimation { ToColor = Colors.Red, Duration = 100 };

        // Act
        first.Behaviors.Add(new BeginAnimationBehavior { Animation = animation });
        second.Behaviors.Add(new BeginAnimationBehavior { Animation = animation });
        host.Advance(100);

        // Assert
        Assert.Equal(Colors.Red, first.BackgroundColor);
        Assert.Equal(Colors.Red, second.BackgroundColor);
    }

    [Fact]
    public void TriggerActionAnimatesEachElementWhenStyleIsShared()
    {
        // Arrange
        var host = new AnimationHost();
        var trigger = new Trigger(typeof(BoxView)) { Property = VisualElement.IsEnabledProperty, Value = false };
        trigger.EnterActions.Add(new BeginAnimationTriggerAction { Animation = new ColorAnimation { ToColor = Colors.Red, Duration = 100 } });
        var style = new Style(typeof(BoxView));
        style.Triggers.Add(trigger);
        var first = host.Attach(new BoxView { Style = style });
        var second = host.Attach(new BoxView { Style = style });

        // Act
        first.IsEnabled = false;
        second.IsEnabled = false;
        host.Advance(100);

        // Assert
        Assert.Equal(Colors.Red, first.BackgroundColor);
        Assert.Equal(Colors.Red, second.BackgroundColor);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void GroupAnimatesEachElementWhenShared(bool parallel)
    {
        // Arrange
        var host = new AnimationHost();
        var first = host.Attach(new BoxView());
        var second = host.Attach(new BoxView());
        var animations = new List<AnimationBase> { new ColorAnimation { ToColor = Colors.Red, Duration = 100 } };
        var action = new BeginAnimationAction { Animation = parallel ? new ParallelAnimation(animations) : new SequentialAnimation(animations) };

        // Act
        action.Execute(first, null);
        action.Execute(second, null);
        host.Advance(100);

        // Assert
        Assert.Equal(Colors.Red, first.BackgroundColor);
        Assert.Equal(Colors.Red, second.BackgroundColor);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ActionAnimatesTargetWhenTargetIsSet(bool nested)
    {
        // Arrange
        var host = new AnimationHost();
        var element = host.Attach(new BoxView());
        var target = host.Attach(new BoxView());
        var animation = new ColorAnimation { Target = target, ToColor = Colors.Red, Duration = 100 };
        var action = new BeginAnimationAction { Animation = nested ? new ParallelAnimation([animation]) : animation };

        // Act
        action.Execute(element, null);
        host.Advance(100);

        // Assert
        Assert.Null(element.BackgroundColor);
        Assert.Equal(Colors.Red, target.BackgroundColor);
    }

    // ------------------------------------------------------------
    // Property
    // ------------------------------------------------------------

    [Fact]
    public void ActionAnimationPropertyIsDeclaredByAction()
    {
        Assert.Equal(typeof(BeginAnimationAction), BeginAnimationAction.AnimationProperty.DeclaringType);
    }
}
