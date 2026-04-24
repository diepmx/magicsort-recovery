using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006A4 RID: 1700
	[Serializable]
	public class SkyJumpCacheModel
	{
		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x0600342E RID: 13358 RVA: 0x00011428 File Offset: 0x0000F628
		// (set) Token: 0x0600342F RID: 13359 RVA: 0x00011430 File Offset: 0x0000F630
		public string TournamentId { get; set; }

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x06003430 RID: 13360 RVA: 0x00011439 File Offset: 0x0000F639
		// (set) Token: 0x06003431 RID: 13361 RVA: 0x00011441 File Offset: 0x0000F641
		public int TournamentType { get; set; }

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x06003432 RID: 13362 RVA: 0x0001144A File Offset: 0x0000F64A
		// (set) Token: 0x06003433 RID: 13363 RVA: 0x00011452 File Offset: 0x0000F652
		public long StartTime { get; set; }

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x06003434 RID: 13364 RVA: 0x0001145B File Offset: 0x0000F65B
		// (set) Token: 0x06003435 RID: 13365 RVA: 0x00011463 File Offset: 0x0000F663
		public long FinishTime { get; set; }

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06003436 RID: 13366 RVA: 0x0001146C File Offset: 0x0000F66C
		// (set) Token: 0x06003437 RID: 13367 RVA: 0x00011474 File Offset: 0x0000F674
		public bool IsFinished { get; set; }

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06003438 RID: 13368 RVA: 0x0001147D File Offset: 0x0000F67D
		// (set) Token: 0x06003439 RID: 13369 RVA: 0x00011485 File Offset: 0x0000F685
		public bool IsClaimed { get; set; }

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x0600343A RID: 13370 RVA: 0x0001148E File Offset: 0x0000F68E
		// (set) Token: 0x0600343B RID: 13371 RVA: 0x00011496 File Offset: 0x0000F696
		public bool IsClaimedLocally { get; set; }

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x0600343C RID: 13372 RVA: 0x0001149F File Offset: 0x0000F69F
		// (set) Token: 0x0600343D RID: 13373 RVA: 0x000114A7 File Offset: 0x0000F6A7
		public int Score { get; set; }

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x0600343E RID: 13374 RVA: 0x000114B0 File Offset: 0x0000F6B0
		// (set) Token: 0x0600343F RID: 13375 RVA: 0x000114B8 File Offset: 0x0000F6B8
		public int MaxScoreReached { get; set; }

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06003440 RID: 13376 RVA: 0x000114C1 File Offset: 0x0000F6C1
		// (set) Token: 0x06003441 RID: 13377 RVA: 0x000114C9 File Offset: 0x0000F6C9
		public int LastSeenScore { get; set; }

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06003442 RID: 13378 RVA: 0x000114D2 File Offset: 0x0000F6D2
		// (set) Token: 0x06003443 RID: 13379 RVA: 0x000114DA File Offset: 0x0000F6DA
		public bool IsIntroduced { get; set; }

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06003444 RID: 13380 RVA: 0x000114E3 File Offset: 0x0000F6E3
		// (set) Token: 0x06003445 RID: 13381 RVA: 0x000114EB File Offset: 0x0000F6EB
		public Dictionary<string, SkyJumpUserDetailsByStepsCacheModel> SkyJumpUserDetailsBySteps { get; set; }

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06003446 RID: 13382 RVA: 0x000114F4 File Offset: 0x0000F6F4
		// (set) Token: 0x06003447 RID: 13383 RVA: 0x000114FC File Offset: 0x0000F6FC
		public Dictionary<string, string> PlayerImages { get; set; }
	}
}
