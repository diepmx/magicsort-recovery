namespace Unity.Notifications.Android
{
	public class PermissionRequest
	{
		public PermissionStatus Status { get; set; }

		private PermissionStatus RequestPermission()
		{
			return default(PermissionStatus);
		}

		private void PermissionResponse(PermissionStatus status)
		{
		}
	}
}
