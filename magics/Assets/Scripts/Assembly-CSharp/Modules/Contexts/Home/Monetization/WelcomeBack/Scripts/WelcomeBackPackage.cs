using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.Monetization.WelcomeBack.Scripts
{
	// Token: 0x02000769 RID: 1897
	[Serializable]
	public class WelcomeBackPackage
	{
		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06003BC8 RID: 15304 RVA: 0x00013AF9 File Offset: 0x00011CF9
		// (set) Token: 0x06003BC9 RID: 15305 RVA: 0x00013B01 File Offset: 0x00011D01
		public string WelcomeBackId { get; set; }

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06003BCA RID: 15306 RVA: 0x00013B0A File Offset: 0x00011D0A
		// (set) Token: 0x06003BCB RID: 15307 RVA: 0x00013B12 File Offset: 0x00011D12
		public List<RewardModel> RewardModels { get; set; }

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06003BCC RID: 15308 RVA: 0x00013B1B File Offset: 0x00011D1B
		// (set) Token: 0x06003BCD RID: 15309 RVA: 0x00013B23 File Offset: 0x00011D23
		public bool IsClaimed { get; set; }
	}
}
