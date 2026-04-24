using System;
using Unity.Notifications.Android;

namespace Unity.Notifications
{
	public struct NotificationDateTimeSchedule : NotificationSchedule
	{
		public DateTime FireTime { get; set; }

		public NotificationRepeatInterval RepeatInterval { get; set; }

		public NotificationDateTimeSchedule(DateTime fireTime, NotificationRepeatInterval repeatInterval = NotificationRepeatInterval.OneTime)
		{
			FireTime = default(DateTime);
			RepeatInterval = default(NotificationRepeatInterval);
		}

		void NotificationSchedule.Schedule(ref AndroidNotification notification)
		{
		}
	}
}
