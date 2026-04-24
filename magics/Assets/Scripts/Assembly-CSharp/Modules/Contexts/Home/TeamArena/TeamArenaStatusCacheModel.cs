using System;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005DA RID: 1498
	public class TeamArenaStatusCacheModel
	{
		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06002D55 RID: 11605 RVA: 0x0000F166 File Offset: 0x0000D366
		// (set) Token: 0x06002D56 RID: 11606 RVA: 0x0000F16E File Offset: 0x0000D36E
		public long StartTime { get; set; }

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06002D57 RID: 11607 RVA: 0x0000F177 File Offset: 0x0000D377
		// (set) Token: 0x06002D58 RID: 11608 RVA: 0x0000F17F File Offset: 0x0000D37F
		public long EndTime { get; set; }

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06002D59 RID: 11609 RVA: 0x0000F188 File Offset: 0x0000D388
		// (set) Token: 0x06002D5A RID: 11610 RVA: 0x0000F190 File Offset: 0x0000D390
		public string TournamentId { get; set; }

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06002D5B RID: 11611 RVA: 0x0000F199 File Offset: 0x0000D399
		// (set) Token: 0x06002D5C RID: 11612 RVA: 0x0000F1A1 File Offset: 0x0000D3A1
		public string TeamId { get; set; }

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06002D5D RID: 11613 RVA: 0x0000F1AA File Offset: 0x0000D3AA
		// (set) Token: 0x06002D5E RID: 11614 RVA: 0x0000F1B2 File Offset: 0x0000D3B2
		public bool IsJoinWindowEnded { get; set; }

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06002D5F RID: 11615 RVA: 0x0000F1BB File Offset: 0x0000D3BB
		// (set) Token: 0x06002D60 RID: 11616 RVA: 0x0000F1C3 File Offset: 0x0000D3C3
		public bool IsFinished { get; set; }

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06002D61 RID: 11617 RVA: 0x0000F1CC File Offset: 0x0000D3CC
		// (set) Token: 0x06002D62 RID: 11618 RVA: 0x0000F1D4 File Offset: 0x0000D3D4
		public bool IsJoined { get; set; }
	}
}
