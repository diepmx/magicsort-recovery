using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.MagicPass.Scripts
{
	// Token: 0x020008E8 RID: 2280
	[Serializable]
	public class MagicPassCacheModel
	{
		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x06004B14 RID: 19220 RVA: 0x000189AD File Offset: 0x00016BAD
		// (set) Token: 0x06004B15 RID: 19221 RVA: 0x000189B5 File Offset: 0x00016BB5
		public string EventId { get; set; }

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x06004B16 RID: 19222 RVA: 0x000189BE File Offset: 0x00016BBE
		// (set) Token: 0x06004B17 RID: 19223 RVA: 0x000189C6 File Offset: 0x00016BC6
		public int EventType { get; set; }

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x06004B18 RID: 19224 RVA: 0x000189CF File Offset: 0x00016BCF
		// (set) Token: 0x06004B19 RID: 19225 RVA: 0x000189D7 File Offset: 0x00016BD7
		public string Segment { get; set; }

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x06004B1A RID: 19226 RVA: 0x000189E0 File Offset: 0x00016BE0
		// (set) Token: 0x06004B1B RID: 19227 RVA: 0x000189E8 File Offset: 0x00016BE8
		public long StartTime { get; set; }

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x06004B1C RID: 19228 RVA: 0x000189F1 File Offset: 0x00016BF1
		// (set) Token: 0x06004B1D RID: 19229 RVA: 0x000189F9 File Offset: 0x00016BF9
		public long FinishTime { get; set; }

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06004B1E RID: 19230 RVA: 0x00018A02 File Offset: 0x00016C02
		// (set) Token: 0x06004B1F RID: 19231 RVA: 0x00018A0A File Offset: 0x00016C0A
		public bool IsFinished { get; set; }

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x06004B20 RID: 19232 RVA: 0x00018A13 File Offset: 0x00016C13
		// (set) Token: 0x06004B21 RID: 19233 RVA: 0x00018A1B File Offset: 0x00016C1B
		public bool IsClaimed { get; set; }

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x06004B22 RID: 19234 RVA: 0x00018A24 File Offset: 0x00016C24
		// (set) Token: 0x06004B23 RID: 19235 RVA: 0x00018A2C File Offset: 0x00016C2C
		public bool IsClaimedLocally { get; set; }

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06004B24 RID: 19236 RVA: 0x00018A35 File Offset: 0x00016C35
		// (set) Token: 0x06004B25 RID: 19237 RVA: 0x00018A3D File Offset: 0x00016C3D
		public int KeyCount { get; set; }

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06004B26 RID: 19238 RVA: 0x00018A46 File Offset: 0x00016C46
		// (set) Token: 0x06004B27 RID: 19239 RVA: 0x00018A4E File Offset: 0x00016C4E
		public int LastSeenKeyCount { get; set; }

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06004B28 RID: 19240 RVA: 0x00018A57 File Offset: 0x00016C57
		// (set) Token: 0x06004B29 RID: 19241 RVA: 0x00018A5F File Offset: 0x00016C5F
		public int LastCompletedStep { get; set; }

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x06004B2A RID: 19242 RVA: 0x00018A68 File Offset: 0x00016C68
		// (set) Token: 0x06004B2B RID: 19243 RVA: 0x00018A70 File Offset: 0x00016C70
		public int LastSeenLobbyButtonKeyCount { get; set; }

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x06004B2C RID: 19244 RVA: 0x00018A79 File Offset: 0x00016C79
		// (set) Token: 0x06004B2D RID: 19245 RVA: 0x00018A81 File Offset: 0x00016C81
		public List<int> ClaimedFreeSteps { get; set; }

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x06004B2E RID: 19246 RVA: 0x00018A8A File Offset: 0x00016C8A
		// (set) Token: 0x06004B2F RID: 19247 RVA: 0x00018A92 File Offset: 0x00016C92
		public List<int> ClaimedPaidSteps { get; set; }

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x06004B30 RID: 19248 RVA: 0x00018A9B File Offset: 0x00016C9B
		// (set) Token: 0x06004B31 RID: 19249 RVA: 0x00018AA3 File Offset: 0x00016CA3
		public bool IsVaultClaimed { get; set; }

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x06004B32 RID: 19250 RVA: 0x00018AAC File Offset: 0x00016CAC
		// (set) Token: 0x06004B33 RID: 19251 RVA: 0x00018AB4 File Offset: 0x00016CB4
		public bool IsPassActivated { get; set; }

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x06004B34 RID: 19252 RVA: 0x00018ABD File Offset: 0x00016CBD
		// (set) Token: 0x06004B35 RID: 19253 RVA: 0x00018AC5 File Offset: 0x00016CC5
		public bool IsPlayOnActive { get; set; }

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x06004B36 RID: 19254 RVA: 0x00018ACE File Offset: 0x00016CCE
		// (set) Token: 0x06004B37 RID: 19255 RVA: 0x00018AD6 File Offset: 0x00016CD6
		public bool IsIntroduced { get; set; }

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x06004B38 RID: 19256 RVA: 0x00018ADF File Offset: 0x00016CDF
		// (set) Token: 0x06004B39 RID: 19257 RVA: 0x00018AE7 File Offset: 0x00016CE7
		public List<string> ClaimedTickets { get; set; }

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06004B3A RID: 19258 RVA: 0x00018AF0 File Offset: 0x00016CF0
		// (set) Token: 0x06004B3B RID: 19259 RVA: 0x00018AF8 File Offset: 0x00016CF8
		public List<MagicPassStepModel> Steps { get; set; }
	}
}
