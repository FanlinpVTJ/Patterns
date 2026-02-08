using UnityEngine;

public class SlackNotifierDecorator : NotifierDecorator
{
    public SlackNotifierDecorator(INotifier wrappedNotifier) : base(wrappedNotifier)
    {
    }

    public override void Send(string message)
    {
        base.Send(message);
        Debug.Log($"[Slack] {message}");
    }
}
