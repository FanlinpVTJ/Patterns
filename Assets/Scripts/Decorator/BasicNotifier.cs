using UnityEngine;

public class BasicNotifier : INotifier
{
    public void Send(string message)
    {
        Debug.Log($"[Basic] {message}");
    }
}
