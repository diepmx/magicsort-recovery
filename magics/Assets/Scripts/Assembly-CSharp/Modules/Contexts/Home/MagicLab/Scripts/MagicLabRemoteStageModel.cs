using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.MagicLab.Scripts
{
	// Token: 0x02000920 RID: 2336
	public class MagicLabRemoteStageModel
	{
		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06004DE8 RID: 19944 RVA: 0x00019779 File Offset: 0x00017979
		// (set) Token: 0x06004DE9 RID: 19945 RVA: 0x00019781 File Offset: 0x00017981
		[JsonProperty("id")]
		public int Id { get; set; }

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x06004DEA RID: 19946 RVA: 0x0001978A File Offset: 0x0001798A
		// (set) Token: 0x06004DEB RID: 19947 RVA: 0x00019792 File Offset: 0x00017992
		[JsonProperty("rewards")]
		public List<RewardModel> RewardModels { get; set; }

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x06004DEC RID: 19948 RVA: 0x0001979B File Offset: 0x0001799B
		// (set) Token: 0x06004DED RID: 19949 RVA: 0x000197A3 File Offset: 0x000179A3
		[JsonProperty("rewardsWithCollection")]
		public List<RewardModel> RewardModelsWithCollection { get; set; }

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x06004DEE RID: 19950 RVA: 0x000197AC File Offset: 0x000179AC
		// (set) Token: 0x06004DEF RID: 19951 RVA: 0x000197B4 File Offset: 0x000179B4
		[JsonProperty("tasks")]
		public List<MagicLabRemoteTaskModel> MagicLabTaskModels { get; set; }
	}
}
