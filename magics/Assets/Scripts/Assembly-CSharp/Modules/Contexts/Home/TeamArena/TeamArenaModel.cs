using System;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005D9 RID: 1497
	public class TeamArenaModel
	{
		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06002D4C RID: 11596 RVA: 0x0000F11A File Offset: 0x0000D31A
		// (set) Token: 0x06002D4D RID: 11597 RVA: 0x0000F122 File Offset: 0x0000D322
		public bool IsEventIntroducedEver { get; set; }

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06002D4E RID: 11598 RVA: 0x0000F12B File Offset: 0x0000D32B
		// (set) Token: 0x06002D4F RID: 11599 RVA: 0x0000F133 File Offset: 0x0000D333
		public bool IsJoinIntroduced { get; set; }

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06002D50 RID: 11600 RVA: 0x0000F13C File Offset: 0x0000D33C
		// (set) Token: 0x06002D51 RID: 11601 RVA: 0x0000F144 File Offset: 0x0000D344
		public bool InfoViewExpanded { get; set; }

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06002D52 RID: 11602 RVA: 0x0000F14D File Offset: 0x0000D34D
		// (set) Token: 0x06002D53 RID: 11603 RVA: 0x0000F155 File Offset: 0x0000D355
		public TeamArenaProgressCacheModel ProgressCache { get; set; }

		// Token: 0x04001925 RID: 6437
		public TeamArenaStatusCacheModel StatusCache;

		// Token: 0x04001926 RID: 6438
		public TeamArenaTournamentCacheModel TournamentCache;
	}
}
