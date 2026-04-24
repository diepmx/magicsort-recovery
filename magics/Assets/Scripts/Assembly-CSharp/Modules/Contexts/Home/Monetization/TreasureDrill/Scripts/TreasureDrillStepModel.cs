using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts
{
	// Token: 0x0200078E RID: 1934
	[Serializable]
	public class TreasureDrillStepModel
	{
		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x06003D20 RID: 15648 RVA: 0x00014227 File Offset: 0x00012427
		// (set) Token: 0x06003D21 RID: 15649 RVA: 0x0001422F File Offset: 0x0001242F
		public int Id { get; set; }

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x06003D22 RID: 15650 RVA: 0x00014238 File Offset: 0x00012438
		// (set) Token: 0x06003D23 RID: 15651 RVA: 0x00014240 File Offset: 0x00012440
		public bool IsClaimed { get; set; }

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x06003D24 RID: 15652 RVA: 0x00014249 File Offset: 0x00012449
		// (set) Token: 0x06003D25 RID: 15653 RVA: 0x00014251 File Offset: 0x00012451
		public RewardModel RewardModel { get; set; }

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x06003D26 RID: 15654 RVA: 0x0001425A File Offset: 0x0001245A
		// (set) Token: 0x06003D27 RID: 15655 RVA: 0x00014262 File Offset: 0x00012462
		public RewardModel RewardModelWithCollection { get; set; }

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x06003D28 RID: 15656 RVA: 0x0001426B File Offset: 0x0001246B
		// (set) Token: 0x06003D29 RID: 15657 RVA: 0x00014273 File Offset: 0x00012473
		public TreasureDrillTaskModel TreasureDrillTaskModel { get; set; }
	}
}
