using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.JetpackRace.Scripts
{
	// Token: 0x020009B4 RID: 2484
	public class JetpackRaceGetNextRaceEndTimeResponseModel
	{
		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x060053A8 RID: 21416 RVA: 0x0001B5B3 File Offset: 0x000197B3
		// (set) Token: 0x060053A9 RID: 21417 RVA: 0x0001B5BB File Offset: 0x000197BB
		[JsonProperty("finishTime")]
		public long FinishTime { get; set; }

		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x060053AA RID: 21418 RVA: 0x0001B5C4 File Offset: 0x000197C4
		// (set) Token: 0x060053AB RID: 21419 RVA: 0x0001B5CC File Offset: 0x000197CC
		[JsonProperty("maxReachableScore")]
		public int MaxReachableScore { get; set; }
	}
}
