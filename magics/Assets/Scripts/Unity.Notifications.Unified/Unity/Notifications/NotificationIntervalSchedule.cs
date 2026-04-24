using System;
using Unity.Notifications.Android;

namespace Unity.Notifications
{
	public struct NotificationIntervalSchedule : NotificationSchedule
	{
		public TimeSpan Interval { get; set; }

		public bool Repeats { get; set; }

		public NotificationIntervalSchedule(TimeSpan interval, bool repeats = false)
		{
			Interval = default(TimeSpan);
			Repeats = false;
		}

		void NotificationSchedule.Schedule(ref AndroidNotification notification)
		{
		}
	}
}
