namespace Unity.Notifications
{
	public struct NotificationCenterArgs
	{
		public static NotificationCenterArgs Default => default(NotificationCenterArgs);

		public NotificationPresentation PresentationOptions { get; set; }

		public string AndroidChannelId { get; set; }

		public string AndroidChannelName { get; set; }

		public string AndroidChannelDescription { get; set; }
	}
}
