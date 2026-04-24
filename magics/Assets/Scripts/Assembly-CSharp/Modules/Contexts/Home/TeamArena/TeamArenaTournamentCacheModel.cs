using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005DB RID: 1499
	public class TeamArenaTournamentCacheModel
	{
		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06002D64 RID: 11620 RVA: 0x0000F1E5 File Offset: 0x0000D3E5
		// (set) Token: 0x06002D65 RID: 11621 RVA: 0x0000F1ED File Offset: 0x0000D3ED
		public bool IsClaimed { get; set; }

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06002D66 RID: 11622 RVA: 0x0000F1F6 File Offset: 0x0000D3F6
		// (set) Token: 0x06002D67 RID: 11623 RVA: 0x0000F1FE File Offset: 0x0000D3FE
		public bool CanContribute { get; set; }

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x06002D68 RID: 11624 RVA: 0x0000F207 File Offset: 0x0000D407
		// (set) Token: 0x06002D69 RID: 11625 RVA: 0x0000F20F File Offset: 0x0000D40F
		public long PreviousElo { get; set; }

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06002D6A RID: 11626 RVA: 0x0000F218 File Offset: 0x0000D418
		// (set) Token: 0x06002D6B RID: 11627 RVA: 0x0000F220 File Offset: 0x0000D420
		public long CurrentElo { get; set; }

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06002D6C RID: 11628 RVA: 0x0000F229 File Offset: 0x0000D429
		// (set) Token: 0x06002D6D RID: 11629 RVA: 0x0000F231 File Offset: 0x0000D431
		public int TeamRank { get; set; }

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06002D6E RID: 11630 RVA: 0x0000F23A File Offset: 0x0000D43A
		// (set) Token: 0x06002D6F RID: 11631 RVA: 0x0000F242 File Offset: 0x0000D442
		public List<TeamArenaTeamData> TeamLeaderboard { get; set; }

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06002D70 RID: 11632 RVA: 0x0000F24B File Offset: 0x0000D44B
		// (set) Token: 0x06002D71 RID: 11633 RVA: 0x0000F253 File Offset: 0x0000D453
		public List<TeamArenaUserData> PlayerLeaderboard { get; set; }
	}
}
