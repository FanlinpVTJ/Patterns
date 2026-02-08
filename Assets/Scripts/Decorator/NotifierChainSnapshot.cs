using System.Collections.Generic;

public sealed class NotifierChainSnapshot
{
    private readonly Dictionary<NotifierChannel, bool> _enabledChannels;

    public NotifierChainSnapshot(Dictionary<NotifierChannel, bool> enabledChannels)
    {
        _enabledChannels = new Dictionary<NotifierChannel, bool>(enabledChannels);
    }

    public bool IsEnabled(NotifierChannel channel)
    {
        return _enabledChannels.TryGetValue(channel, out bool isEnabled) && isEnabled;
    }

    public Dictionary<NotifierChannel, bool> ToDictionary()
    {
        return new Dictionary<NotifierChannel, bool>(_enabledChannels);
    }
}
