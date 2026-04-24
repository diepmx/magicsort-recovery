using System;
using UnityEngine;

namespace Modules.Infrastructure.Notifications.Scripts
{
	// Token: 0x020000F5 RID: 245
	[CreateAssetMenu(fileName = "LocalNotificationSo", menuName = "Notifications/LocalNotificationSo")]
	public class LocalNotificationSo : ScriptableObject
	{
		// Token: 0x04000363 RID: 867
		public int Id;

		// Token: 0x04000364 RID: 868
		public string Title;

		// Token: 0x04000365 RID: 869
		public string Message;
	}
}
