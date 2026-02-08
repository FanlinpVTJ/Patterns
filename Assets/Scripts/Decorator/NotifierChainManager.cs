using System.Collections.Generic;

public sealed class NotifierChainManager
{
    private static readonly NotifierChannel[] BuildOrder =
    {
        NotifierChannel.Sms,
        NotifierChannel.Slack
    };

    private readonly Dictionary<NotifierChannel, bool> _enabledChannels = new();
    private readonly Stack<NotifierChainSnapshot> _undoHistory = new();
    private readonly Stack<NotifierChainSnapshot> _redoHistory = new();

    public NotifierChainManager()
    {
        foreach (NotifierChannel channel in BuildOrder)
        {
            _enabledChannels[channel] = false;
        }
    }

    public void SetEnabled(NotifierChannel channel, bool enabled)
    {
        bool currentValue = IsEnabled(channel);
        if (currentValue == enabled)
        {
            return;
        }

        SaveForUndo();
        _enabledChannels[channel] = enabled;
        _redoHistory.Clear();
    }

    public bool IsEnabled(NotifierChannel channel)
    {
        return _enabledChannels.TryGetValue(channel, out bool enabled) && enabled;
    }

    public bool Undo()
    {
        if (_undoHistory.Count == 0)
        {
            return false;
        }

        _redoHistory.Push(CreateSnapshot());
        Restore(_undoHistory.Pop());
        return true;
    }

    public bool Redo()
    {
        if (_redoHistory.Count == 0)
        {
            return false;
        }

        _undoHistory.Push(CreateSnapshot());
        Restore(_redoHistory.Pop());
        return true;
    }

    public INotifier BuildNotifier()
    {
        INotifier notifier = new BasicNotifier();

        foreach (NotifierChannel channel in BuildOrder)
        {
            if (!IsEnabled(channel))
            {
                continue;
            }

            notifier = Wrap(notifier, channel);
        }

        return notifier;
    }

    private void SaveForUndo()
    {
        _undoHistory.Push(CreateSnapshot());
    }

    private NotifierChainSnapshot CreateSnapshot()
    {
        return new NotifierChainSnapshot(_enabledChannels);
    }

    private void Restore(NotifierChainSnapshot snapshot)
    {
        Dictionary<NotifierChannel, bool> restored = snapshot.ToDictionary();
        _enabledChannels.Clear();

        foreach (KeyValuePair<NotifierChannel, bool> pair in restored)
        {
            _enabledChannels[pair.Key] = pair.Value;
        }
    }

    private static INotifier Wrap(INotifier notifier, NotifierChannel channel)
    {
        return channel switch
        {
            NotifierChannel.Sms => new SmsNotifierDecorator(notifier),
            NotifierChannel.Slack => new SlackNotifierDecorator(notifier),
            _ => notifier
        };
    }
}
