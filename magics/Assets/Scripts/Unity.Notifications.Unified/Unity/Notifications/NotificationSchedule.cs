using Unity.Notifications.Android;

namespace Unity.Notifications
{
	public interface NotificationSchedule
	{
		internal void Schedule(ref AndroidNotification notification);
	}
}
