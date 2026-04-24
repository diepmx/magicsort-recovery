using System;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005F4 RID: 1524
	public struct TeamArenaLobbyIconViewModel
	{
		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06002DFB RID: 11771 RVA: 0x0000F478 File Offset: 0x0000D678
		public bool IsNotificationContainerVisible
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06002DFC RID: 11772 RVA: 0x0000F47B File Offset: 0x0000D67B
		public bool IsRankContainerVisible
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040019B2 RID: 6578
		public bool IsVisible;

		// Token: 0x040019B3 RID: 6579
		public int NotificationCount;

		// Token: 0x040019B4 RID: 6580
		public bool ShowExclamationMark;

		// Token: 0x040019B5 RID: 6581
		public int UserTeamRank;

		// Token: 0x040019B6 RID: 6582
		public bool IsJoinTextVisible;

		// Token: 0x040019B7 RID: 6583
		public DateTime EventEndDate;
	}
}
