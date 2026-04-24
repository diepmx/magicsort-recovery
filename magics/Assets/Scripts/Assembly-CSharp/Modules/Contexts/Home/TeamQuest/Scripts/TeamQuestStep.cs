using System;
using Modules.Contexts.Application.Reward.Scripts;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.TeamQuest.Scripts
{
	// Token: 0x020005AE RID: 1454
	public class TeamQuestStep
	{
		// Token: 0x04001819 RID: 6169
		[JsonProperty("chestID")]
		public int ChestID;

		// Token: 0x0400181A RID: 6170
		[JsonProperty("reward")]
		public RewardModel Reward;

		// Token: 0x0400181B RID: 6171
		[JsonProperty("rewardWithCollection")]
		public RewardModel RewardWithCollection;

		// Token: 0x0400181C RID: 6172
		[JsonProperty("requiredTeamScore")]
		public int RequiredTeamScore;
	}
}
