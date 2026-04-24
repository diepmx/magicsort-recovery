using System;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005DC RID: 1500
	public class TeamArenaProgressCacheModel
	{
		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06002D73 RID: 11635 RVA: 0x0000F264 File Offset: 0x0000D464
		// (set) Token: 0x06002D74 RID: 11636 RVA: 0x0000F26C File Offset: 0x0000D46C
		public int Progress { get; set; }

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06002D75 RID: 11637 RVA: 0x0000F275 File Offset: 0x0000D475
		// (set) Token: 0x06002D76 RID: 11638 RVA: 0x0000F27D File Offset: 0x0000D47D
		public int LastClaimedStep { get; set; }

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06002D77 RID: 11639 RVA: 0x0000F286 File Offset: 0x0000D486
		// (set) Token: 0x06002D78 RID: 11640 RVA: 0x0000F28E File Offset: 0x0000D48E
		public int CurrentStep { get; set; }

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06002D79 RID: 11641 RVA: 0x0000F297 File Offset: 0x0000D497
		// (set) Token: 0x06002D7A RID: 11642 RVA: 0x0000F29F File Offset: 0x0000D49F
		public int CurrentProgressInStep { get; set; }

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06002D7B RID: 11643 RVA: 0x0000F2A8 File Offset: 0x0000D4A8
		// (set) Token: 0x06002D7C RID: 11644 RVA: 0x0000F2B0 File Offset: 0x0000D4B0
		public int LastSeenStep { get; set; }

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06002D7D RID: 11645 RVA: 0x0000F2B9 File Offset: 0x0000D4B9
		// (set) Token: 0x06002D7E RID: 11646 RVA: 0x0000F2C1 File Offset: 0x0000D4C1
		public int LastSeenProgressInStep { get; set; }

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06002D7F RID: 11647 RVA: 0x0000F2CA File Offset: 0x0000D4CA
		// (set) Token: 0x06002D80 RID: 11648 RVA: 0x0000F2D2 File Offset: 0x0000D4D2
		public int LobbyProgressCount { get; set; }
	}
}
