using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.WheelOfFortune
{
	// Token: 0x020004A0 RID: 1184
	public class WheelOfFortuneRemoteTaskModel
	{
		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06002120 RID: 8480 RVA: 0x0000B4C5 File Offset: 0x000096C5
		// (set) Token: 0x06002121 RID: 8481 RVA: 0x0000B4CD File Offset: 0x000096CD
		[JsonProperty("taskType")]
		public WheelOfFortuneTaskType WheelOfFortuneTaskType { get; set; }

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06002122 RID: 8482 RVA: 0x0000B4D6 File Offset: 0x000096D6
		// (set) Token: 0x06002123 RID: 8483 RVA: 0x0000B4DE File Offset: 0x000096DE
		[JsonProperty("amount")]
		public int RequiredAmount { get; set; }
	}
}
