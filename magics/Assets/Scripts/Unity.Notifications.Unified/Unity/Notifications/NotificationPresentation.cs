using System;

namespace Unity.Notifications
{
	[Flags]
	public enum NotificationPresentation
	{
		Alert = 1,
		Badge = 2,
		Sound = 4,
		Vibrate = 8
	}
}
