using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008C6 RID: 2246
	[Serializable]
	public class MagicStreakGaeConfigModel
	{
		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06004979 RID: 18809 RVA: 0x000180BF File Offset: 0x000162BF
		// (set) Token: 0x0600497A RID: 18810 RVA: 0x000180C7 File Offset: 0x000162C7
		public bool IsEnable { get; set; }

		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x0600497B RID: 18811 RVA: 0x000180D0 File Offset: 0x000162D0
		// (set) Token: 0x0600497C RID: 18812 RVA: 0x000180D8 File Offset: 0x000162D8
		public int FirstLevelToShow { get; set; }

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x0600497D RID: 18813 RVA: 0x000180E1 File Offset: 0x000162E1
		// (set) Token: 0x0600497E RID: 18814 RVA: 0x000180E9 File Offset: 0x000162E9
		public int EventType { get; set; }

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x0600497F RID: 18815 RVA: 0x000180F2 File Offset: 0x000162F2
		// (set) Token: 0x06004980 RID: 18816 RVA: 0x000180FA File Offset: 0x000162FA
		public List<int> StreakMultipliers { get; set; }

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x06004981 RID: 18817 RVA: 0x00018103 File Offset: 0x00016303
		// (set) Token: 0x06004982 RID: 18818 RVA: 0x0001810B File Offset: 0x0001630B
		public List<MagicStreakGaeRewardStepModel> RewardStepsW { get; set; }

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x06004983 RID: 18819 RVA: 0x00018114 File Offset: 0x00016314
		// (set) Token: 0x06004984 RID: 18820 RVA: 0x0001811C File Offset: 0x0001631C
		public List<MagicStreakGaeRewardStepModel> RewardStepsDH { get; set; }

		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x06004985 RID: 18821 RVA: 0x00018125 File Offset: 0x00016325
		// (set) Token: 0x06004986 RID: 18822 RVA: 0x0001812D File Offset: 0x0001632D
		public List<MagicStreakGaeRewardStepModel> RewardStepsNPP { get; set; }

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x06004987 RID: 18823 RVA: 0x00018136 File Offset: 0x00016336
		// (set) Token: 0x06004988 RID: 18824 RVA: 0x0001813E File Offset: 0x0001633E
		public List<MagicStreakGaeRewardStepModel> RewardStepsWithCollectionW { get; set; }

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x06004989 RID: 18825 RVA: 0x00018147 File Offset: 0x00016347
		// (set) Token: 0x0600498A RID: 18826 RVA: 0x0001814F File Offset: 0x0001634F
		public List<MagicStreakGaeRewardStepModel> RewardStepsWithCollectionDH { get; set; }

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x0600498B RID: 18827 RVA: 0x00018158 File Offset: 0x00016358
		// (set) Token: 0x0600498C RID: 18828 RVA: 0x00018160 File Offset: 0x00016360
		public List<MagicStreakGaeRewardStepModel> RewardStepsWithCollectionNPP { get; set; }
	}
}
