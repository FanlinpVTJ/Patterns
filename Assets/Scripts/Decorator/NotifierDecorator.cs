public abstract class NotifierDecorator : INotifier
{
    protected readonly INotifier WrappedNotifier;

    protected NotifierDecorator(INotifier wrappedNotifier)
    {
        WrappedNotifier = wrappedNotifier;
    }

    public virtual void Send(string message)
    {
        WrappedNotifier.Send(message);
    }
}
