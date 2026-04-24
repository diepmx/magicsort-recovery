using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.MiniGame.Scripts
{
	// Token: 0x02000839 RID: 2105
	[Serializable]
	public class MiniGameConfigModel
	{
		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x06004394 RID: 17300 RVA: 0x0001645C File Offset: 0x0001465C
		// (set) Token: 0x06004395 RID: 17301 RVA: 0x00016464 File Offset: 0x00014664
		public bool IsEnabled { get; set; }

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06004396 RID: 17302 RVA: 0x0001646D File Offset: 0x0001466D
		// (set) Token: 0x06004397 RID: 17303 RVA: 0x00016475 File Offset: 0x00014675
		public int EventType { get; set; }

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06004398 RID: 17304 RVA: 0x0001647E File Offset: 0x0001467E
		// (set) Token: 0x06004399 RID: 17305 RVA: 0x00016486 File Offset: 0x00014686
		public int FirstLevelToShow { get; set; }

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x0600439A RID: 17306 RVA: 0x0001648F File Offset: 0x0001468F
		// (set) Token: 0x0600439B RID: 17307 RVA: 0x00016497 File Offset: 0x00014697
		public int InitialTridentCount { get; set; }

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x0600439C RID: 17308 RVA: 0x000164A0 File Offset: 0x000146A0
		// (set) Token: 0x0600439D RID: 17309 RVA: 0x000164A8 File Offset: 0x000146A8
		public int NormalLevelTridentCount { get; set; }

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x0600439E RID: 17310 RVA: 0x000164B1 File Offset: 0x000146B1
		// (set) Token: 0x0600439F RID: 17311 RVA: 0x000164B9 File Offset: 0x000146B9
		public int HardLevelTridentCount { get; set; }

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x060043A0 RID: 17312 RVA: 0x000164C2 File Offset: 0x000146C2
		// (set) Token: 0x060043A1 RID: 17313 RVA: 0x000164CA File Offset: 0x000146CA
		public int SuperHardLevelTridentCount { get; set; }

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x060043A2 RID: 17314 RVA: 0x000164D3 File Offset: 0x000146D3
		// (set) Token: 0x060043A3 RID: 17315 RVA: 0x000164DB File Offset: 0x000146DB
		public int FirstTryMultiplier { get; set; }

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x060043A4 RID: 17316 RVA: 0x000164E4 File Offset: 0x000146E4
		// (set) Token: 0x060043A5 RID: 17317 RVA: 0x000164EC File Offset: 0x000146EC
		public int JellyFishHitPercentagePerMove { get; set; }

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x060043A6 RID: 17318 RVA: 0x000164F5 File Offset: 0x000146F5
		// (set) Token: 0x060043A7 RID: 17319 RVA: 0x000164FD File Offset: 0x000146FD
		public bool AutoOpenEnabledOnFinish { get; set; }

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x060043A8 RID: 17320 RVA: 0x00016506 File Offset: 0x00014706
		// (set) Token: 0x060043A9 RID: 17321 RVA: 0x0001650E File Offset: 0x0001470E
		public List<RewardModel> Rewards { get; set; }

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x060043AA RID: 17322 RVA: 0x00016517 File Offset: 0x00014717
		// (set) Token: 0x060043AB RID: 17323 RVA: 0x0001651F File Offset: 0x0001471F
		public List<RewardModel> RewardsWithCollection { get; set; }
	}
}
