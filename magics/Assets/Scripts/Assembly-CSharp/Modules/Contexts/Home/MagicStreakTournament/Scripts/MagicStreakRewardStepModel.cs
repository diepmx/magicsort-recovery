using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x0200087C RID: 2172
	[Serializable]
	public class MagicStreakRewardStepModel
	{
		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x0600461A RID: 17946 RVA: 0x0001702D File Offset: 0x0001522D
		// (set) Token: 0x0600461B RID: 17947 RVA: 0x00017035 File Offset: 0x00015235
		public int Score { get; set; }

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x0600461C RID: 17948 RVA: 0x0001703E File Offset: 0x0001523E
		// (set) Token: 0x0600461D RID: 17949 RVA: 0x00017046 File Offset: 0x00015246
		public RewardModel RewardModel { get; set; }
	}
}
