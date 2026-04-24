using System;
using System.Runtime.CompilerServices;
using Unity.Notifications;

namespace NotificationSamples
{
	// Token: 0x02000035 RID: 53
	public class GameNotificationsPlatform : IDisposable
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060000EF RID: 239 RVA: 0x00002422 File Offset: 0x00000622
		// (remove) Token: 0x060000F0 RID: 240 RVA: 0x00002424 File Offset: 0x00000624
		public event Action<GameNotification> NotificationReceived
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00002426 File Offset: 0x00000626
		public GameNotificationsPlatform(NotificationCenterArgs args)
		{
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000242E File Offset: 0x0000062E
		public NotificationsPermissionRequest RequestNotificationPermission()
		{
			return null;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00002431 File Offset: 0x00000631
		public GameNotification CreateNotification()
		{
			return null;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00002434 File Offset: 0x00000634
		public void ScheduleNotification(GameNotification gameNotification, DateTime deliveryTime)
		{
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00002436 File Offset: 0x00000636
		public void CancelNotification(int notificationId)
		{
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00002438 File Offset: 0x00000638
		public void DismissNotification(int notificationId)
		{
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000243A File Offset: 0x0000063A
		public void CancelAllScheduledNotifications()
		{
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000243C File Offset: 0x0000063C
		public void DismissAllDisplayedNotifications()
		{
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000243E File Offset: 0x0000063E
		public GameNotification GetLastNotification()
		{
			return null;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00002441 File Offset: 0x00000641
		public void OnForeground()
		{
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00002443 File Offset: 0x00000643
		public void OnBackground()
		{
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00002445 File Offset: 0x00000645
		public void Dispose()
		{
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00002447 File Offset: 0x00000647
		private void OnLocalNotificationReceived(Notification notification)
		{
		}
	}
}
