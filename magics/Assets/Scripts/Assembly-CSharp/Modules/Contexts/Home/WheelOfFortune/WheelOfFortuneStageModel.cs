using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.WheelOfFortune
{
	// Token: 0x0200049B RID: 1179
	[Serializable]
	public class WheelOfFortuneStageModel
	{
		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x060020C8 RID: 8392 RVA: 0x0000B30A File Offset: 0x0000950A
		// (set) Token: 0x060020C9 RID: 8393 RVA: 0x0000B312 File Offset: 0x00009512
		public int Id { get; set; }

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x060020CA RID: 8394 RVA: 0x0000B31B File Offset: 0x0000951B
		// (set) Token: 0x060020CB RID: 8395 RVA: 0x0000B323 File Offset: 0x00009523
		public List<RewardModel> RewardModels { get; set; }

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x060020CC RID: 8396 RVA: 0x0000B32C File Offset: 0x0000952C
		// (set) Token: 0x060020CD RID: 8397 RVA: 0x0000B334 File Offset: 0x00009534
		public List<RewardModel> RewardModelsWithCollection { get; set; }

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x060020CE RID: 8398 RVA: 0x0000B33D File Offset: 0x0000953D
		// (set) Token: 0x060020CF RID: 8399 RVA: 0x0000B345 File Offset: 0x00009545
		public WheelOfFortuneTaskModel WheelOfFortuneTaskModel { get; set; }

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x060020D0 RID: 8400 RVA: 0x0000B34E File Offset: 0x0000954E
		// (set) Token: 0x060020D1 RID: 8401 RVA: 0x0000B356 File Offset: 0x00009556
		public bool IsLastStage { get; set; }
	}
}
