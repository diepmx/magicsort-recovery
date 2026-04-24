using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.MiniGame.Scripts
{
	// Token: 0x0200083B RID: 2107
	[Serializable]
	public class MiniGameCacheModel
	{
		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x060043B2 RID: 17330 RVA: 0x0001655A File Offset: 0x0001475A
		// (set) Token: 0x060043B3 RID: 17331 RVA: 0x00016562 File Offset: 0x00014762
		public string EventId { get; set; }

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x060043B4 RID: 17332 RVA: 0x0001656B File Offset: 0x0001476B
		// (set) Token: 0x060043B5 RID: 17333 RVA: 0x00016573 File Offset: 0x00014773
		public string Segment { get; set; }

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x060043B6 RID: 17334 RVA: 0x0001657C File Offset: 0x0001477C
		// (set) Token: 0x060043B7 RID: 17335 RVA: 0x00016584 File Offset: 0x00014784
		public long StartTime { get; set; }

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x060043B8 RID: 17336 RVA: 0x0001658D File Offset: 0x0001478D
		// (set) Token: 0x060043B9 RID: 17337 RVA: 0x00016595 File Offset: 0x00014795
		public long FinishTime { get; set; }

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x060043BA RID: 17338 RVA: 0x0001659E File Offset: 0x0001479E
		// (set) Token: 0x060043BB RID: 17339 RVA: 0x000165A6 File Offset: 0x000147A6
		public bool IsClaimed { get; set; }

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x060043BC RID: 17340 RVA: 0x000165AF File Offset: 0x000147AF
		// (set) Token: 0x060043BD RID: 17341 RVA: 0x000165B7 File Offset: 0x000147B7
		public int TridentCount { get; set; }

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x060043BE RID: 17342 RVA: 0x000165C0 File Offset: 0x000147C0
		// (set) Token: 0x060043BF RID: 17343 RVA: 0x000165C8 File Offset: 0x000147C8
		public int LastTridentIncreaseCount { get; set; }

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x060043C0 RID: 17344 RVA: 0x000165D1 File Offset: 0x000147D1
		// (set) Token: 0x060043C1 RID: 17345 RVA: 0x000165D9 File Offset: 0x000147D9
		public int CurrentStage { get; set; }

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x060043C2 RID: 17346 RVA: 0x000165E2 File Offset: 0x000147E2
		// (set) Token: 0x060043C3 RID: 17347 RVA: 0x000165EA File Offset: 0x000147EA
		public int CurrentStageSeedIndex { get; set; }

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x060043C4 RID: 17348 RVA: 0x000165F3 File Offset: 0x000147F3
		// (set) Token: 0x060043C5 RID: 17349 RVA: 0x000165FB File Offset: 0x000147FB
		public int CurrentStageBoosterHitPercentage { get; set; }

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x060043C6 RID: 17350 RVA: 0x00016604 File Offset: 0x00014804
		// (set) Token: 0x060043C7 RID: 17351 RVA: 0x0001660C File Offset: 0x0001480C
		public List<int> CurrentStageHitCells { get; set; }

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x060043C8 RID: 17352 RVA: 0x00016615 File Offset: 0x00014815
		// (set) Token: 0x060043C9 RID: 17353 RVA: 0x0001661D File Offset: 0x0001481D
		public List<int> ClaimedStages { get; set; }

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x060043CA RID: 17354 RVA: 0x00016626 File Offset: 0x00014826
		// (set) Token: 0x060043CB RID: 17355 RVA: 0x0001662E File Offset: 0x0001482E
		public int CurrentStageUsedTridentCount { get; set; }
	}
}
