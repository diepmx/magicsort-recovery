using System;
using System.Collections.Generic;
using Modules.Contexts.Home.WheelOfFortune.Scripts.UI;

namespace Modules.Contexts.Home.WheelOfFortune
{
	// Token: 0x0200049A RID: 1178
	[Serializable]
	public class WheelOfFortuneCacheModel
	{
		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x060020A9 RID: 8361 RVA: 0x0000B203 File Offset: 0x00009403
		// (set) Token: 0x060020AA RID: 8362 RVA: 0x0000B20B File Offset: 0x0000940B
		public string EventId { get; set; }

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x060020AB RID: 8363 RVA: 0x0000B214 File Offset: 0x00009414
		// (set) Token: 0x060020AC RID: 8364 RVA: 0x0000B21C File Offset: 0x0000941C
		public string Segment { get; set; }

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x060020AD RID: 8365 RVA: 0x0000B225 File Offset: 0x00009425
		// (set) Token: 0x060020AE RID: 8366 RVA: 0x0000B22D File Offset: 0x0000942D
		public WheelOfFortuneUserType UserType { get; set; }

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x060020AF RID: 8367 RVA: 0x0000B236 File Offset: 0x00009436
		// (set) Token: 0x060020B0 RID: 8368 RVA: 0x0000B23E File Offset: 0x0000943E
		public int Progress { get; set; }

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x060020B1 RID: 8369 RVA: 0x0000B247 File Offset: 0x00009447
		// (set) Token: 0x060020B2 RID: 8370 RVA: 0x0000B24F File Offset: 0x0000944F
		public int LastSeenProgress { get; set; }

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x060020B3 RID: 8371 RVA: 0x0000B258 File Offset: 0x00009458
		// (set) Token: 0x060020B4 RID: 8372 RVA: 0x0000B260 File Offset: 0x00009460
		public List<WheelOfFortuneStageModel> Stages { get; set; }

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x060020B5 RID: 8373 RVA: 0x0000B269 File Offset: 0x00009469
		// (set) Token: 0x060020B6 RID: 8374 RVA: 0x0000B271 File Offset: 0x00009471
		public List<int> ClaimedStageIndexes { get; set; }

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x060020B7 RID: 8375 RVA: 0x0000B27A File Offset: 0x0000947A
		// (set) Token: 0x060020B8 RID: 8376 RVA: 0x0000B282 File Offset: 0x00009482
		public List<int> ClaimedStagesSpinIndexes { get; set; }

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x060020B9 RID: 8377 RVA: 0x0000B28B File Offset: 0x0000948B
		// (set) Token: 0x060020BA RID: 8378 RVA: 0x0000B293 File Offset: 0x00009493
		public List<WheelOfFortuneSpinStrategy> ClaimedStagesSpinStrategies { get; set; }

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x060020BB RID: 8379 RVA: 0x0000B29C File Offset: 0x0000949C
		// (set) Token: 0x060020BC RID: 8380 RVA: 0x0000B2A4 File Offset: 0x000094A4
		public bool IsClosedByCollectionReward { get; set; }

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x060020BD RID: 8381 RVA: 0x0000B2AD File Offset: 0x000094AD
		// (set) Token: 0x060020BE RID: 8382 RVA: 0x0000B2B5 File Offset: 0x000094B5
		public long StartTime { get; set; }

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x060020BF RID: 8383 RVA: 0x0000B2BE File Offset: 0x000094BE
		// (set) Token: 0x060020C0 RID: 8384 RVA: 0x0000B2C6 File Offset: 0x000094C6
		public long FinishTime { get; set; }

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x060020C1 RID: 8385 RVA: 0x0000B2CF File Offset: 0x000094CF
		// (set) Token: 0x060020C2 RID: 8386 RVA: 0x0000B2D7 File Offset: 0x000094D7
		public bool IsClaimed { get; set; }

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x060020C3 RID: 8387 RVA: 0x0000B2E0 File Offset: 0x000094E0
		// (set) Token: 0x060020C4 RID: 8388 RVA: 0x0000B2E8 File Offset: 0x000094E8
		public int LastSeenLobbyButtonProgress { get; set; }

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x060020C5 RID: 8389 RVA: 0x0000B2F1 File Offset: 0x000094F1
		// (set) Token: 0x060020C6 RID: 8390 RVA: 0x0000B2F9 File Offset: 0x000094F9
		public bool SpinAlertSeenOnLobbyButton { get; set; }
	}
}
