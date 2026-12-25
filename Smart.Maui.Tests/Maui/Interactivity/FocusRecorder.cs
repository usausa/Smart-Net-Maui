namespace Smart.Maui.Interactivity;

using Microsoft.Maui.Handlers;

internal sealed class FocusRecorder(List<IView> requested)
    : ViewHandler<IView, object>(ViewMapper, new CommandMapper<IView, FocusRecorder>(ViewCommandMapper)
    {
        [nameof(IView.Focus)] = (_, view, args) =>
        {
            requested.Add(view);
            if (args is FocusRequest request)
            {
                request.TrySetResult(true);
            }
        }
    })
{
    protected override object CreatePlatformView() => new();
}
