using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.DailyReward.Scripts
{
	// Token: 0x02000A53 RID: 2643
	public class DailyRewardEventInfoResponse
	{
		// Token: 0x170010FF RID: 4351
		// (get) Token: 0x060059C2 RID: 22978 RVA: 0x0001D69C File Offset: 0x0001B89C
		// (set) Token: 0x060059C3 RID: 22979 RVA: 0x0001D6A4 File Offset: 0x0001B8A4
		[JsonProperty("eventID")]
		public string EventId { get; set; }

		// Token: 0x17001100 RID: 4352
		// (get) Token: 0x060059C4 RID: 22980 RVA: 0x0001D6AD File Offset: 0x0001B8AD
		// (set) Token: 0x060059C5 RID: 22981 RVA: 0x0001D6B5 File Offset: 0x0001B8B5
		[JsonProperty("eventType")]
		public int EventType { get; set; }

		// Token: 0x17001101 RID: 4353
		// (get) Token: 0x060059C6 RID: 22982 RVA: 0x0001D6BE File Offset: 0x0001B8BE
		// (set) Token: 0x060059C7 RID: 22983 RVA: 0x0001D6C6 File Offset: 0x0001B8C6
		[JsonProperty("startTime")]
		public long StartTime { get; set; }

		// Token: 0x17001102 RID: 4354
		// (get) Token: 0x060059C8 RID: 22984 RVA: 0x0001D6CF File Offset: 0x0001B8CF
		// (set) Token: 0x060059C9 RID: 22985 RVA: 0x0001D6D7 File Offset: 0x0001B8D7
		[JsonProperty("finishTime")]
		public long FinishTime { get; set; }

		// Token: 0x17001103 RID: 4355
		// (get) Token: 0x060059CA RID: 22986 RVA: 0x0001D6E0 File Offset: 0x0001B8E0
		// (set) Token: 0x060059CB RID: 22987 RVA: 0x0001D6E8 File Offset: 0x0001B8E8
		[JsonProperty("segment")]
		public string Segment { get; set; }
	}
}
