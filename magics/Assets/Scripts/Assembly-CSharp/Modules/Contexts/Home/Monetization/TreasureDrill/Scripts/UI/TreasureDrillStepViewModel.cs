using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI
{
	// Token: 0x020007B0 RID: 1968
	public class TreasureDrillStepViewModel
	{
		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06003EB2 RID: 16050 RVA: 0x00014A00 File Offset: 0x00012C00
		// (set) Token: 0x06003EB3 RID: 16051 RVA: 0x00014A08 File Offset: 0x00012C08
		public TreasureDrillTaskType TreasureDrillTaskType { get; set; }

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06003EB4 RID: 16052 RVA: 0x00014A11 File Offset: 0x00012C11
		// (set) Token: 0x06003EB5 RID: 16053 RVA: 0x00014A19 File Offset: 0x00012C19
		public RewardModel RewardModel { get; private set; }

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06003EB6 RID: 16054 RVA: 0x00014A22 File Offset: 0x00012C22
		// (set) Token: 0x06003EB7 RID: 16055 RVA: 0x00014A2A File Offset: 0x00012C2A
		public int StepIndex { get; set; }

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06003EB8 RID: 16056 RVA: 0x00014A33 File Offset: 0x00012C33
		// (set) Token: 0x06003EB9 RID: 16057 RVA: 0x00014A3B File Offset: 0x00012C3B
		public bool IsLocked { get; set; }

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06003EBA RID: 16058 RVA: 0x00014A44 File Offset: 0x00012C44
		// (set) Token: 0x06003EBB RID: 16059 RVA: 0x00014A4C File Offset: 0x00012C4C
		public bool IsClaimed { get; set; }

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x06003EBC RID: 16060 RVA: 0x00014A55 File Offset: 0x00012C55
		// (set) Token: 0x06003EBD RID: 16061 RVA: 0x00014A5D File Offset: 0x00012C5D
		public bool IsClaimable { get; set; }

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x06003EBE RID: 16062 RVA: 0x00014A66 File Offset: 0x00012C66
		// (set) Token: 0x06003EBF RID: 16063 RVA: 0x00014A6E File Offset: 0x00012C6E
		public int RequiredAmount { get; set; }

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x06003EC0 RID: 16064 RVA: 0x00014A77 File Offset: 0x00012C77
		// (set) Token: 0x06003EC1 RID: 16065 RVA: 0x00014A7F File Offset: 0x00012C7F
		public int PreviousAmount { get; set; }

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06003EC2 RID: 16066 RVA: 0x00014A88 File Offset: 0x00012C88
		// (set) Token: 0x06003EC3 RID: 16067 RVA: 0x00014A90 File Offset: 0x00012C90
		public int CurrentAmount { get; set; }

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x06003EC4 RID: 16068 RVA: 0x00014A99 File Offset: 0x00012C99
		// (set) Token: 0x06003EC5 RID: 16069 RVA: 0x00014AA1 File Offset: 0x00012CA1
		public bool IsClaimableSeen { get; set; }

		// Token: 0x06003EC6 RID: 16070 RVA: 0x00014AAA File Offset: 0x00012CAA
		public TreasureDrillStepViewModel(int stepIndex, TreasureDrillTaskType treasureDrillTaskType, RewardModel rewardModel, bool isClaimed, bool isLocked, int previousAmount, int currentAmount, bool isClaimable, bool isClaimableSeen, int requiredAmount)
		{
		}
	}
}
