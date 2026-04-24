using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005D8 RID: 1496
	[Serializable]
	public class TeamArenaStepModel
	{
		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06002D47 RID: 11591 RVA: 0x0000F0F0 File Offset: 0x0000D2F0
		// (set) Token: 0x06002D48 RID: 11592 RVA: 0x0000F0F8 File Offset: 0x0000D2F8
		public int RequiredProgress { get; set; }

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06002D49 RID: 11593 RVA: 0x0000F101 File Offset: 0x0000D301
		// (set) Token: 0x06002D4A RID: 11594 RVA: 0x0000F109 File Offset: 0x0000D309
		public RewardModel RewardModel { get; set; }
	}
}
