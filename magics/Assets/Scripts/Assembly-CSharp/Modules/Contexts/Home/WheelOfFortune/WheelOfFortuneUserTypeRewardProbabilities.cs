using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.WheelOfFortune
{
	// Token: 0x02000496 RID: 1174
	[Serializable]
	public class WheelOfFortuneUserTypeRewardProbabilities
	{
		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06002090 RID: 8336 RVA: 0x0000B130 File Offset: 0x00009330
		// (set) Token: 0x06002091 RID: 8337 RVA: 0x0000B138 File Offset: 0x00009338
		public List<WheelOfFortuneRewardProbability> WithCollection { get; set; }

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06002092 RID: 8338 RVA: 0x0000B141 File Offset: 0x00009341
		// (set) Token: 0x06002093 RID: 8339 RVA: 0x0000B149 File Offset: 0x00009349
		public List<WheelOfFortuneRewardProbability> WithoutCollection { get; set; }
	}
}
