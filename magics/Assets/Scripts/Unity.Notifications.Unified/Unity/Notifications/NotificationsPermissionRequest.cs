using Unity.Notifications.Android;
using UnityEngine;

namespace Unity.Notifications
{
	public class NotificationsPermissionRequest : CustomYieldInstruction
	{
		private PermissionRequest request;

		public override bool keepWaiting => false;

		public NotificationsPermissionStatus Status => default(NotificationsPermissionStatus);

		internal NotificationsPermissionRequest(int options)
		{
		}
	}
}
