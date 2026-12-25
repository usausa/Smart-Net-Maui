namespace Smart.Maui.Interactivity;

[ContentProperty("Actions")]
public abstract class ActionBehaviorBase<TBindable> : BehaviorBase<TBindable>
    where TBindable : BindableObject
{
    private readonly List<IAction> actions = [];

    public IList<IAction> Actions => actions;

    protected void InvokeActions(object? parameter)
    {
        if (AssociatedObject is null)
        {
            return;
        }

        foreach (var action in actions)
        {
            action.Execute(AssociatedObject, parameter);
        }
    }

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();

        foreach (var action in actions)
        {
            if (action is BindableObject bindable)
            {
                bindable.BindingContext = BindingContext;
            }
        }
    }
}
