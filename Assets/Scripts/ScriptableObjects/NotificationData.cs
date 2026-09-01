using UnityEngine;

[CreateAssetMenu(fileName = "Notification", menuName = "Scriptable Objects/NotificationData")]
public class NotificationData : ScriptableObject
{
    [System.Serializable]
    public struct NotificationEntry
    {
        public string notificationName;
        public string sender;
        public string notificationNode;
    }

    public NotificationEntry[] notifications;
}
