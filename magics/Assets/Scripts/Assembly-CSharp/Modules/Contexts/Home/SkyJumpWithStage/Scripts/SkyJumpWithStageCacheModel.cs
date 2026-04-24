using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x0200066D RID: 1645
	[Serializable]
	public class SkyJumpWithStageCacheModel
	{
		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06003149 RID: 12617 RVA: 0x00010381 File Offset: 0x0000E581
		// (set) Token: 0x0600314A RID: 12618 RVA: 0x00010389 File Offset: 0x0000E589
		public string TournamentId { get; set; }

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x0600314B RID: 12619 RVA: 0x00010392 File Offset: 0x0000E592
		// (set) Token: 0x0600314C RID: 12620 RVA: 0x0001039A File Offset: 0x0000E59A
		public int TournamentType { get; set; }

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x0600314D RID: 12621 RVA: 0x000103A3 File Offset: 0x0000E5A3
		// (set) Token: 0x0600314E RID: 12622 RVA: 0x000103AB File Offset: 0x0000E5AB
		public long StartTime { get; set; }

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x0600314F RID: 12623 RVA: 0x000103B4 File Offset: 0x0000E5B4
		// (set) Token: 0x06003150 RID: 12624 RVA: 0x000103BC File Offset: 0x0000E5BC
		public long FinishTime { get; set; }

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06003151 RID: 12625 RVA: 0x000103C5 File Offset: 0x0000E5C5
		// (set) Token: 0x06003152 RID: 12626 RVA: 0x000103CD File Offset: 0x0000E5CD
		public bool IsFinished { get; set; }

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06003153 RID: 12627 RVA: 0x000103D6 File Offset: 0x0000E5D6
		// (set) Token: 0x06003154 RID: 12628 RVA: 0x000103DE File Offset: 0x0000E5DE
		public bool IsClaimed { get; set; }

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06003155 RID: 12629 RVA: 0x000103E7 File Offset: 0x0000E5E7
		// (set) Token: 0x06003156 RID: 12630 RVA: 0x000103EF File Offset: 0x0000E5EF
		public bool IsClaimedLocally { get; set; }

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06003157 RID: 12631 RVA: 0x000103F8 File Offset: 0x0000E5F8
		// (set) Token: 0x06003158 RID: 12632 RVA: 0x00010400 File Offset: 0x0000E600
		public int Score { get; set; }

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06003159 RID: 12633 RVA: 0x00010409 File Offset: 0x0000E609
		// (set) Token: 0x0600315A RID: 12634 RVA: 0x00010411 File Offset: 0x0000E611
		public int MaxScoreReached { get; set; }

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x0600315B RID: 12635 RVA: 0x0001041A File Offset: 0x0000E61A
		// (set) Token: 0x0600315C RID: 12636 RVA: 0x00010422 File Offset: 0x0000E622
		public int LastSeenScore { get; set; }

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x0600315D RID: 12637 RVA: 0x0001042B File Offset: 0x0000E62B
		// (set) Token: 0x0600315E RID: 12638 RVA: 0x00010433 File Offset: 0x0000E633
		public bool IsIntroduced { get; set; }

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x0600315F RID: 12639 RVA: 0x0001043C File Offset: 0x0000E63C
		// (set) Token: 0x06003160 RID: 12640 RVA: 0x00010444 File Offset: 0x0000E644
		public Dictionary<string, SkyJumpWithStageUserDetailsByStepsCacheModel> SkyJumpWithStageUserDetailsBySteps { get; set; }

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06003161 RID: 12641 RVA: 0x0001044D File Offset: 0x0000E64D
		// (set) Token: 0x06003162 RID: 12642 RVA: 0x00010455 File Offset: 0x0000E655
		public Dictionary<string, string> PlayerImages { get; set; }

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06003163 RID: 12643 RVA: 0x0001045E File Offset: 0x0000E65E
		// (set) Token: 0x06003164 RID: 12644 RVA: 0x00010466 File Offset: 0x0000E666
		public int CurrentStage { get; set; }
	}
}
