using UnityEngine;

namespace Unity.Notifications.Android
{
	internal struct NotificationManagerJni
	{
		private AndroidJavaClass klass;

		private AndroidJavaObject self;

		public AndroidJavaObject KEY_FIRE_TIME;

		public AndroidJavaObject KEY_ID;

		public AndroidJavaObject KEY_INTENT_DATA;

		public AndroidJavaObject KEY_LARGE_ICON;

		public AndroidJavaObject KEY_REPEAT_INTERVAL;

		public AndroidJavaObject KEY_NOTIFICATION;

		public AndroidJavaObject KEY_SMALL_ICON;

		public AndroidJavaObject KEY_SHOW_IN_FOREGROUND;

		public AndroidJavaObject KEY_BIG_PICTURE;

		public string KEY_BIG_LARGE_ICON;

		public string KEY_BIG_CONTENT_TITLE;

		public string KEY_BIG_SUMMARY_TEXT;

		public string KEY_BIG_CONTENT_DESCRIPTION;

		public string KEY_BIG_SHOW_WHEN_COLLAPSED;

		private string getNotificationFromIntent;

		private string setNotificationIcon;

		private string setNotificationColor;

		private string getNotificationColor;

		private string setNotificationUsesChronometer;

		private string setNotificationGroupAlertBehavior;

		private string getNotificationGroupAlertBehavior;

		private string getNotificationChannelId;

		private string scheduleNotification;

		private string createNotificationBuilder;

		public NotificationManagerJni(AndroidJavaClass clazz, AndroidJavaObject obj)
		{
			klass = null;
			self = null;
			KEY_FIRE_TIME = null;
			KEY_ID = null;
			KEY_INTENT_DATA = null;
			KEY_LARGE_ICON = null;
			KEY_REPEAT_INTERVAL = null;
			KEY_NOTIFICATION = null;
			KEY_SMALL_ICON = null;
			KEY_SHOW_IN_FOREGROUND = null;
			KEY_BIG_PICTURE = null;
			KEY_BIG_LARGE_ICON = null;
			KEY_BIG_CONTENT_TITLE = null;
			KEY_BIG_SUMMARY_TEXT = null;
			KEY_BIG_CONTENT_DESCRIPTION = null;
			KEY_BIG_SHOW_WHEN_COLLAPSED = null;
			getNotificationFromIntent = null;
			setNotificationIcon = null;
			setNotificationColor = null;
			getNotificationColor = null;
			setNotificationUsesChronometer = null;
			setNotificationGroupAlertBehavior = null;
			getNotificationGroupAlertBehavior = null;
			getNotificationChannelId = null;
			scheduleNotification = null;
			createNotificationBuilder = null;
		}

		private void CollectMethods(AndroidJavaClass clazz)
		{
		}

		public AndroidJavaObject GetNotificationFromIntent(AndroidJavaObject intent)
		{
			return null;
		}

		public void SetNotificationIcon(AndroidJavaObject builder, AndroidJavaObject keyName, string icon)
		{
		}

		public void SetNotificationColor(AndroidJavaObject builder, int color)
		{
		}

		public Color? GetNotificationColor(AndroidJavaObject notification)
		{
			return null;
		}

		public void SetNotificationUsesChronometer(AndroidJavaObject builder, bool usesStopwatch)
		{
		}

		public void SetNotificationGroupAlertBehavior(AndroidJavaObject builder, int groupAlertBehaviour)
		{
		}

		public int GetNotificationGroupAlertBehavior(AndroidJavaObject notification)
		{
			return 0;
		}

		public string GetNotificationChannelId(AndroidJavaObject notification)
		{
			return null;
		}

		public void RegisterNotificationChannelGroup(AndroidNotificationChannelGroup group)
		{
		}

		public void RegisterNotificationChannel(AndroidNotificationChannel channel)
		{
		}

		public AndroidJavaObject[] GetNotificationChannels()
		{
			return null;
		}

		public void DeleteNotificationChannelGroup(string id)
		{
		}

		public void DeleteNotificationChannel(string channelId)
		{
		}

		public int ScheduleNotification(AndroidJavaObject notificationBuilder, bool customized)
		{
			return 0;
		}

		public bool CheckIfPendingNotificationIsRegistered(int id)
		{
			return false;
		}

		public void CancelPendingNotification(int id)
		{
		}

		public void CancelDisplayedNotification(int id)
		{
		}

		public void CancelAllPendingNotificationIntents()
		{
		}

		public void CancelAllNotifications()
		{
		}

		public int CheckNotificationStatus(int id)
		{
			return 0;
		}

		public void ShowNotificationSettings(string channelId)
		{
		}

		public AndroidJavaObject CreateNotificationBuilder(string channelId)
		{
			return null;
		}

		public void SetupBigPictureStyle(AndroidJavaObject builder, BigPictureStyle bigPicture)
		{
		}

		public bool CanScheduleExactAlarms()
		{
			return false;
		}

		public PermissionStatus AreNotificationsEnabled()
		{
			return default(PermissionStatus);
		}
	}
}
