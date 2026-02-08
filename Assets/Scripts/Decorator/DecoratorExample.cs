using UnityEngine;

public class DecoratorExample : MonoBehaviour
{
    [SerializeField] private string message = "Decorator pattern in action";
    private NotifierChainManager _chainManager;

    private void Start()
    {
        _chainManager = new NotifierChainManager();

        Send("Initial");

        _chainManager.SetEnabled(NotifierChannel.Sms, true);
        Send("SMS enabled");

        _chainManager.SetEnabled(NotifierChannel.Slack, true);
        Send("Slack enabled");

        _chainManager.SetEnabled(NotifierChannel.Sms, false);
        Send("SMS disabled");

        if (_chainManager.Undo())
        {
            Send("Undo");
        }

        if (_chainManager.Redo())
        {
            Send("Redo");
        }
    }

    private void Send(string stage)
    {
        INotifier notifier = _chainManager.BuildNotifier();
        notifier.Send($"{message} | Stage: {stage}");
    }
}
