using UnityEngine;

public class SmsNotifierDecorator : NotifierDecorator
{
    public SmsNotifierDecorator(INotifier wrappedNotifier) : base(wrappedNotifier)
    {
    }

    public override void Send(string message)
    {
        base.Send(message);
        Debug.Log($"[SMS] {message}");
    }
}
