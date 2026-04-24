using UnityEngine;

namespace Unity.Notifications
{
	public class QueryLastRespondedNotificationOp : CustomYieldInstruction
	{
		private Notification? notification;

		private QueryLastRespondedNotificationState state;

		public override bool keepWaiting => false;

		public QueryLastRespondedNotificationState State => default(QueryLastRespondedNotificationState);

		public Notification Notification => default(Notification);

		internal QueryLastRespondedNotificationOp()
		{
		}
	}
}
