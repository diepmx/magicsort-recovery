using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Collection.Scripts
{
	// Token: 0x02000A70 RID: 2672
	[Serializable]
	public class CollectionConfigModel
	{
		// Token: 0x17001110 RID: 4368
		// (get) Token: 0x06005A64 RID: 23140 RVA: 0x0001D92D File Offset: 0x0001BB2D
		// (set) Token: 0x06005A65 RID: 23141 RVA: 0x0001D935 File Offset: 0x0001BB35
		public bool IsEnabled { get; set; }

		// Token: 0x17001111 RID: 4369
		// (get) Token: 0x06005A66 RID: 23142 RVA: 0x0001D93E File Offset: 0x0001BB3E
		// (set) Token: 0x06005A67 RID: 23143 RVA: 0x0001D946 File Offset: 0x0001BB46
		public int EventType { get; set; }

		// Token: 0x17001112 RID: 4370
		// (get) Token: 0x06005A68 RID: 23144 RVA: 0x0001D94F File Offset: 0x0001BB4F
		// (set) Token: 0x06005A69 RID: 23145 RVA: 0x0001D957 File Offset: 0x0001BB57
		public int FirstLevelToShow { get; set; }

		// Token: 0x17001113 RID: 4371
		// (get) Token: 0x06005A6A RID: 23146 RVA: 0x0001D960 File Offset: 0x0001BB60
		// (set) Token: 0x06005A6B RID: 23147 RVA: 0x0001D968 File Offset: 0x0001BB68
		public int MinBundleDownloadLevel { get; set; }

		// Token: 0x17001114 RID: 4372
		// (get) Token: 0x06005A6C RID: 23148 RVA: 0x0001D971 File Offset: 0x0001BB71
		// (set) Token: 0x06005A6D RID: 23149 RVA: 0x0001D979 File Offset: 0x0001BB79
		public List<CollectionCardMultiplierModel> CardMultipliers { get; set; }

		// Token: 0x17001115 RID: 4373
		// (get) Token: 0x06005A6E RID: 23150 RVA: 0x0001D982 File Offset: 0x0001BB82
		// (set) Token: 0x06005A6F RID: 23151 RVA: 0x0001D98A File Offset: 0x0001BB8A
		public List<CollectionBonusChestModel> BonusChests { get; set; }

		// Token: 0x17001116 RID: 4374
		// (get) Token: 0x06005A70 RID: 23152 RVA: 0x0001D993 File Offset: 0x0001BB93
		// (set) Token: 0x06005A71 RID: 23153 RVA: 0x0001D99B File Offset: 0x0001BB9B
		public List<CollectionThemeRewardModel> ThemeRewards { get; set; }

		// Token: 0x17001117 RID: 4375
		// (get) Token: 0x06005A72 RID: 23154 RVA: 0x0001D9A4 File Offset: 0x0001BBA4
		// (set) Token: 0x06005A73 RID: 23155 RVA: 0x0001D9AC File Offset: 0x0001BBAC
		public RewardModel CollectionReward { get; set; }

		// Token: 0x17001118 RID: 4376
		// (get) Token: 0x06005A74 RID: 23156 RVA: 0x0001D9B5 File Offset: 0x0001BBB5
		// (set) Token: 0x06005A75 RID: 23157 RVA: 0x0001D9BD File Offset: 0x0001BBBD
		public RewardModel GoldCollectionReward { get; set; }
	}
}
