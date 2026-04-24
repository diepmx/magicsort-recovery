using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.MagicLab.Scripts
{
	// Token: 0x0200091B RID: 2331
	[Serializable]
	public class MagicLabStage
	{
		// Token: 0x17000E5D RID: 3677
		// (get) Token: 0x06004D94 RID: 19860 RVA: 0x000195A6 File Offset: 0x000177A6
		// (set) Token: 0x06004D95 RID: 19861 RVA: 0x000195AE File Offset: 0x000177AE
		public int Id { get; set; }

		// Token: 0x17000E5E RID: 3678
		// (get) Token: 0x06004D96 RID: 19862 RVA: 0x000195B7 File Offset: 0x000177B7
		// (set) Token: 0x06004D97 RID: 19863 RVA: 0x000195BF File Offset: 0x000177BF
		public RewardModel RewardModel { get; set; }

		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x06004D98 RID: 19864 RVA: 0x000195C8 File Offset: 0x000177C8
		// (set) Token: 0x06004D99 RID: 19865 RVA: 0x000195D0 File Offset: 0x000177D0
		public RewardModel RewardModelWithCollection { get; set; }

		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x06004D9A RID: 19866 RVA: 0x000195D9 File Offset: 0x000177D9
		// (set) Token: 0x06004D9B RID: 19867 RVA: 0x000195E1 File Offset: 0x000177E1
		public bool IsClaimed { get; set; }

		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x06004D9C RID: 19868 RVA: 0x000195EA File Offset: 0x000177EA
		// (set) Token: 0x06004D9D RID: 19869 RVA: 0x000195F2 File Offset: 0x000177F2
		public bool CompletedSeen { get; set; }

		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x06004D9E RID: 19870 RVA: 0x000195FB File Offset: 0x000177FB
		// (set) Token: 0x06004D9F RID: 19871 RVA: 0x00019603 File Offset: 0x00017803
		public bool TwoTasksCompletedForcePopUpShowed { get; set; }

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x06004DA0 RID: 19872 RVA: 0x0001960C File Offset: 0x0001780C
		// (set) Token: 0x06004DA1 RID: 19873 RVA: 0x00019614 File Offset: 0x00017814
		public List<MagicLabTaskModel> MagicLabTaskModels { get; set; }
	}
}
