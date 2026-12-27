namespace Smart.Maui;

public static class VisualElementExtensions
{
    // ------------------------------------------------------------
    // Tree
    // ------------------------------------------------------------

    public static bool IsEnabledInTree(this VisualElement element)
    {
        for (Element? current = element; current is not null; current = current.Parent)
        {
            if ((current is VisualElement visual) && !visual.IsEnabled)
            {
                return false;
            }
        }

        return true;
    }

    public static bool IsVisibleInTree(this VisualElement element)
    {
        for (Element? current = element; current is not null; current = current.Parent)
        {
            if ((current is VisualElement visual) && !visual.IsVisible)
            {
                return false;
            }
        }

        return true;
    }
}
