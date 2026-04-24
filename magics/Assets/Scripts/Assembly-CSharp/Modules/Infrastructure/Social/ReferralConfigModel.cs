using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000E0 RID: 224
	public class ReferralConfigModel
	{
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0000354C File Offset: 0x0000174C
		// (set) Token: 0x060005D4 RID: 1492 RVA: 0x00003554 File Offset: 0x00001754
		public bool IsEnabled { get; set; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0000355D File Offset: 0x0000175D
		// (set) Token: 0x060005D6 RID: 1494 RVA: 0x00003565 File Offset: 0x00001765
		public bool UseBackendUrl { get; set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0000356E File Offset: 0x0000176E
		// (set) Token: 0x060005D8 RID: 1496 RVA: 0x00003576 File Offset: 0x00001776
		public string PlayStoreUrl { get; set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x0000357F File Offset: 0x0000177F
		// (set) Token: 0x060005DA RID: 1498 RVA: 0x00003587 File Offset: 0x00001787
		public string AppStoreUrl { get; set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x00003590 File Offset: 0x00001790
		// (set) Token: 0x060005DC RID: 1500 RVA: 0x00003598 File Offset: 0x00001798
		public int Milestone { get; set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x000035A1 File Offset: 0x000017A1
		// (set) Token: 0x060005DE RID: 1502 RVA: 0x000035A9 File Offset: 0x000017A9
		public List<RewardModel> ReferralRewards { get; set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x000035B2 File Offset: 0x000017B2
		// (set) Token: 0x060005E0 RID: 1504 RVA: 0x000035BA File Offset: 0x000017BA
		public int MaxRewardLimit { get; set; }
	}
}
