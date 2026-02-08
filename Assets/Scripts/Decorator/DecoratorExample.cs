using UnityEngine;

public class DecoratorExample : MonoBehaviour
{
    [SerializeField] private string message = "Decorator pattern in action";

    private void Start()
    {
        INotifier notifier = new BasicNotifier();
        notifier = new SmsNotifierDecorator(notifier);
        notifier = new SlackNotifierDecorator(notifier);

        notifier.Send(message);
    }
}
