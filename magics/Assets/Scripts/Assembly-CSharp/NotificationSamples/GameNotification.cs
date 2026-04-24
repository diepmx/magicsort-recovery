using System;
using Unity.Notifications;

namespace NotificationSamples
{
	// Token: 0x02000034 RID: 52
	public class GameNotification
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x000277B4 File Offset: 0x000259B4
		public Notification InternalNotification
		{
			get
			{
				return default(Notification);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x000277CC File Offset: 0x000259CC
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x000023FC File Offset: 0x000005FC
		public int? Id
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x000023FE File Offset: 0x000005FE
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00002401 File Offset: 0x00000601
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

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00002403 File Offset: 0x00000603
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x00002406 File Offset: 0x00000606
		public string Body
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00002408 File Offset: 0x00000608
		// (set) Token: 0x060000EA RID: 234 RVA: 0x0000240B File Offset: 0x0000060B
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

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000EB RID: 235 RVA: 0x0000240D File Offset: 0x0000060D
		// (set) Token: 0x060000EC RID: 236 RVA: 0x00002410 File Offset: 0x00000610
		public int BadgeNumber
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00002412 File Offset: 0x00000612
		public GameNotification()
		{
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000241A File Offset: 0x0000061A
		internal GameNotification(Notification notification)
		{
		}

		// Token: 0x0400011B RID: 283
		private Notification internalNotification;
	}
}
