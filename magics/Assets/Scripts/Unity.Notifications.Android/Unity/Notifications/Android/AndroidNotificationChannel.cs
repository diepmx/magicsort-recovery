namespace Unity.Notifications.Android
{
	public struct AndroidNotificationChannel
	{
		public string Id { get; set; }

		public string Name { get; set; }

		public string Description { get; set; }

		public string Group { get; set; }

		public Importance Importance { get; set; }

		public bool CanBypassDnd { get; set; }

		public bool CanShowBadge { get; set; }

		public bool EnableLights { get; set; }

		public bool EnableVibration { get; set; }

		public long[] VibrationPattern { get; set; }

		public LockScreenVisibility LockScreenVisibility { get; set; }

		public bool Enabled => false;

		public AndroidNotificationChannel(string id, string name, string description, Importance importance)
		{
			Id = null;
			Name = null;
			Description = null;
			Group = null;
			Importance = default(Importance);
			CanBypassDnd = false;
			CanShowBadge = false;
			EnableLights = false;
			EnableVibration = false;
			VibrationPattern = null;
			LockScreenVisibility = default(LockScreenVisibility);
		}
	}
}
