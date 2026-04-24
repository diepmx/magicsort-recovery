using System;
using UnityEngine;

namespace Unity.Notifications.Android
{
	public struct AndroidNotification
	{
		private Color m_Color;

		private TimeSpan m_RepeatInterval;

		private DateTime m_CustomTimestamp;

		private bool m_SilentInForeground;

		private BigPictureStyle? m_BigPictureStyle;

		public string Title { get; set; }

		public string Text { get; set; }

		public string SmallIcon { get; set; }

		public DateTime FireTime { get; set; }

		public TimeSpan? RepeatInterval
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string LargeIcon { get; set; }

		public NotificationStyle Style { get; set; }

		public Color? Color
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int Number { get; set; }

		public bool ShouldAutoCancel { get; set; }

		public bool UsesStopwatch { get; set; }

		public string Group { get; set; }

		public bool GroupSummary { get; set; }

		public GroupAlertBehaviours GroupAlertBehaviour { get; set; }

		public string SortKey { get; set; }

		public string IntentData { get; set; }

		public bool ShowTimestamp { get; set; }

		public DateTime CustomTimestamp
		{
			get
			{
				return default(DateTime);
			}
			set
			{
			}
		}

		public bool ShowInForeground
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public BigPictureStyle? BigPicture
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		internal bool ShowCustomTimestamp { get; set; }

		public AndroidNotification(string title, string text, DateTime fireTime)
		{
			Title = null;
			Text = null;
			SmallIcon = null;
			FireTime = default(DateTime);
			LargeIcon = null;
			Style = default(NotificationStyle);
			Number = 0;
			ShouldAutoCancel = false;
			UsesStopwatch = false;
			Group = null;
			GroupSummary = false;
			GroupAlertBehaviour = default(GroupAlertBehaviours);
			SortKey = null;
			IntentData = null;
			ShowTimestamp = false;
			ShowCustomTimestamp = false;
			m_Color = default(Color);
			m_RepeatInterval = default(TimeSpan);
			m_CustomTimestamp = default(DateTime);
			m_SilentInForeground = false;
			m_BigPictureStyle = null;
		}

		public AndroidNotification(string title, string text, DateTime fireTime, TimeSpan repeatInterval)
		{
			Title = null;
			Text = null;
			SmallIcon = null;
			FireTime = default(DateTime);
			LargeIcon = null;
			Style = default(NotificationStyle);
			Number = 0;
			ShouldAutoCancel = false;
			UsesStopwatch = false;
			Group = null;
			GroupSummary = false;
			GroupAlertBehaviour = default(GroupAlertBehaviours);
			SortKey = null;
			IntentData = null;
			ShowTimestamp = false;
			ShowCustomTimestamp = false;
			m_Color = default(Color);
			m_RepeatInterval = default(TimeSpan);
			m_CustomTimestamp = default(DateTime);
			m_SilentInForeground = false;
			m_BigPictureStyle = null;
		}

		public AndroidNotification(string title, string text, DateTime fireTime, TimeSpan repeatInterval, string smallIcon)
		{
			Title = null;
			Text = null;
			SmallIcon = null;
			FireTime = default(DateTime);
			LargeIcon = null;
			Style = default(NotificationStyle);
			Number = 0;
			ShouldAutoCancel = false;
			UsesStopwatch = false;
			Group = null;
			GroupSummary = false;
			GroupAlertBehaviour = default(GroupAlertBehaviours);
			SortKey = null;
			IntentData = null;
			ShowTimestamp = false;
			ShowCustomTimestamp = false;
			m_Color = default(Color);
			m_RepeatInterval = default(TimeSpan);
			m_CustomTimestamp = default(DateTime);
			m_SilentInForeground = false;
			m_BigPictureStyle = null;
		}
	}
}
