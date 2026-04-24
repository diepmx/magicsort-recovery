using System;
using Modules.Contexts.Application.Inventory.Scripts;

namespace Modules.Contexts.Application.Reward.Scripts
{
	// Token: 0x02000B88 RID: 2952
	public class RewardQueueModel
	{
		// Token: 0x170012E1 RID: 4833
		// (get) Token: 0x060064FF RID: 25855 RVA: 0x00020C26 File Offset: 0x0001EE26
		// (set) Token: 0x06006500 RID: 25856 RVA: 0x00020C2E File Offset: 0x0001EE2E
		public RewardModel RewardModel { get; set; }

		// Token: 0x170012E2 RID: 4834
		// (get) Token: 0x06006501 RID: 25857 RVA: 0x00020C37 File Offset: 0x0001EE37
		// (set) Token: 0x06006502 RID: 25858 RVA: 0x00020C3F File Offset: 0x0001EE3F
		public CurrencyEarnReason CurrencyEarnReason { get; set; }
	}
}
