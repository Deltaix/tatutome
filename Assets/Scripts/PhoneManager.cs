using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PhoneManager : MonoBehaviour
{
    [SerializeField]
    private NotificationData notificationsDatabase;
    private List<Notification> notifications;
    private static PhoneManager _instance;

    public static PhoneManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<PhoneManager>();
                if (_instance == null)
                {
                    GameObject singleton = new GameObject("PhoneManager");
                    _instance = singleton.AddComponent<PhoneManager>();
                }
            }
            return _instance;
        }
    }

    void Awake()
    {
        DontDestroyOnLoad(this);
    }

    void Start()
    {
        InitializeNotifications();
    }

    private void InitializeNotifications()
    {
        notifications = new List<Notification>();
        if (notificationsDatabase != null && notificationsDatabase.notifications != null)
        {
            foreach (
                NotificationData.NotificationEntry entry in notificationsDatabase.notifications
            )
            {
                notifications.Add(
                    new Notification(entry.notificationName, entry.sender, entry.notificationNode)
                );
            }
        }
    }

    public void AddNotification(string notificationNode)
    {
        bool hadUnreadNotifications = HasUnreadNotifications();

        Notification foundNotification = FindNotificationByNode(notificationNode);
        if (foundNotification != null)
        {
            foundNotification.IsShown = true;
            if (!hadUnreadNotifications)
            {
                UIManager.Instance.ShowNotificationIcon(true);
            }
        }
    }

    private Notification FindNotificationByNode(string notificationNode)
    {
        return notifications.Find(x => x.MessageNode == notificationNode);
    }

    public bool HasUnreadNotifications()
    {
        return notifications.Any(x => x.IsShown && !x.IsRead);
    }

    // TODO: In the future it should take an index to know which one
    public void ReadNotification()
    {
        Notification notification = FindFirstUnread();
        notification.IsRead = true;
        UIManager.Instance.OnNotificationStart();
        DialogueManager.Instance.StartNode(notification.MessageNode);
        if (!HasUnreadNotifications())
        {
            UIManager.Instance.ShowNotificationIcon(false);
        }
    }

    // TODO: When read notification takes an index, this wont make sense so delete it
    private Notification FindFirstUnread()
    {
        return notifications.First(x => x.IsShown && !x.IsRead);
    }

    private class Notification
    {
        private string _name;
        private string _sender;
        private string _messageNode;
        public string MessageNode
        {
            get => _messageNode;
        }
        private bool _isShown;
        public bool IsShown
        {
            get => _isShown;
            set => _isShown = value;
        }
        private bool _isRead;
        public bool IsRead
        {
            get => _isRead;
            set => _isRead = value;
        }

        public Notification(string name, string sender, string messageNode)
        {
            _name = name;
            _sender = sender;
            _messageNode = messageNode;
            _isShown = false;
            _isRead = false;
        }
    }
}
