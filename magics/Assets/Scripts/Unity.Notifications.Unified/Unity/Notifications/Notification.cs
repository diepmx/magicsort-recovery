using Unity.Notifications.Android;

namespace Unity.Notifications
{
	public struct Notification
	{
		private AndroidNotification notification;

		public int? Identifier { get; set; }

		public string Title
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string Text
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string Data
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int Badge
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool ShowInForeground { get; set; }

		public string Group
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool IsGroupSummary
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static explicit operator AndroidNotification(Notification n)
		{
			return default(AndroidNotification);
		}

		internal Notification(AndroidNotification notification, int id)
		{
			this.notification = default(AndroidNotification);
			Identifier = null;
			ShowInForeground = false;
		}
	}
}
