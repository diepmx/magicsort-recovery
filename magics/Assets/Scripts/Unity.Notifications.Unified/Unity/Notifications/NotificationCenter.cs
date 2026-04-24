using System;
using System.Runtime.CompilerServices;
using Unity.Notifications.Android;

namespace Unity.Notifications
{
	public static class NotificationCenter
	{
		public delegate void NotificationReceivedCallback(Notification notification);

		private static bool s_Initialized;

		private static NotificationCenterArgs s_Args;

		private static bool s_OnNotificationReceivedSet;

		[Obsolete("Use QueryLastRespondedNotification instead.")]
		public static Notification? LastRespondedNotification => null;

		private static event NotificationReceivedCallback s_OnNotificationReceived
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static event NotificationReceivedCallback OnNotificationReceived
		{
			add
			{
			}
			remove
			{
			}
		}

		private static void NotificationReceived(AndroidNotificationIntentData data)
		{
		}

		public static void Initialize(NotificationCenterArgs args)
		{
		}

		public static NotificationsPermissionRequest RequestPermission()
		{
			return null;
		}

		private static void CheckInitialized()
		{
		}

		public static int ScheduleNotification<T>(Notification notification, T schedule) where T : NotificationSchedule
		{
			return 0;
		}

		public static int ScheduleNotification<T>(Notification notification, string category, T schedule) where T : NotificationSchedule
		{
			return 0;
		}

		public static QueryLastRespondedNotificationOp QueryLastRespondedNotification()
		{
			return null;
		}

		public static void CancelScheduledNotification(int id)
		{
		}

		public static void CancelDeliveredNotification(int id)
		{
		}

		public static void CancelAllScheduledNotifications()
		{
		}

		public static void CancelAllDeliveredNotifications()
		{
		}

		public static void ClearBadge()
		{
		}

		public static void OpenNotificationSettings(NotificationSettingsSection section = NotificationSettingsSection.Application)
		{
		}
	}
}
