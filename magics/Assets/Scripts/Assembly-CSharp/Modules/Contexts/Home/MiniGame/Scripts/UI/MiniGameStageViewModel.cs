using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.MiniGame.Scripts.UI
{
	// Token: 0x02000850 RID: 2128
	public class MiniGameStageViewModel
	{
		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x060044B0 RID: 17584 RVA: 0x000169A2 File Offset: 0x00014BA2
		// (set) Token: 0x060044B1 RID: 17585 RVA: 0x000169AA File Offset: 0x00014BAA
		public int StageIndex { get; set; }

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x060044B2 RID: 17586 RVA: 0x000169B3 File Offset: 0x00014BB3
		// (set) Token: 0x060044B3 RID: 17587 RVA: 0x000169BB File Offset: 0x00014BBB
		public RewardModel Reward { get; set; }

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x060044B4 RID: 17588 RVA: 0x000169C4 File Offset: 0x00014BC4
		// (set) Token: 0x060044B5 RID: 17589 RVA: 0x000169CC File Offset: 0x00014BCC
		public bool IsClaimed { get; set; }

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x060044B6 RID: 17590 RVA: 0x000169D5 File Offset: 0x00014BD5
		// (set) Token: 0x060044B7 RID: 17591 RVA: 0x000169DD File Offset: 0x00014BDD
		public bool IsClaimable { get; set; }

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x060044B8 RID: 17592 RVA: 0x000169E6 File Offset: 0x00014BE6
		// (set) Token: 0x060044B9 RID: 17593 RVA: 0x000169EE File Offset: 0x00014BEE
		public bool IsCurrentReward { get; set; }

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x060044BA RID: 17594 RVA: 0x000169F7 File Offset: 0x00014BF7
		// (set) Token: 0x060044BB RID: 17595 RVA: 0x000169FF File Offset: 0x00014BFF
		public bool IsFirstReward { get; set; }

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x060044BC RID: 17596 RVA: 0x00016A08 File Offset: 0x00014C08
		// (set) Token: 0x060044BD RID: 17597 RVA: 0x00016A10 File Offset: 0x00014C10
		public bool IsLastReward { get; set; }

		// Token: 0x060044BE RID: 17598 RVA: 0x00016A19 File Offset: 0x00014C19
		public MiniGameStageViewModel(int stageIndex, RewardModel reward, bool isClaimed, bool isClaimable, bool isCurrentReward, bool isFirstReward, bool isLastReward)
		{
		}
	}
}
