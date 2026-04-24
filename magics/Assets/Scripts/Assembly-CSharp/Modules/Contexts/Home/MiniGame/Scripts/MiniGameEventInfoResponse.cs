using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.MiniGame.Scripts
{
	// Token: 0x0200083D RID: 2109
	public class MiniGameEventInfoResponse
	{
		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x060043F4 RID: 17396 RVA: 0x000166A2 File Offset: 0x000148A2
		// (set) Token: 0x060043F5 RID: 17397 RVA: 0x000166AA File Offset: 0x000148AA
		[JsonProperty("eventID")]
		public string EventId { get; set; }

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x060043F6 RID: 17398 RVA: 0x000166B3 File Offset: 0x000148B3
		// (set) Token: 0x060043F7 RID: 17399 RVA: 0x000166BB File Offset: 0x000148BB
		[JsonProperty("eventType")]
		public int EventType { get; set; }

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x060043F8 RID: 17400 RVA: 0x000166C4 File Offset: 0x000148C4
		// (set) Token: 0x060043F9 RID: 17401 RVA: 0x000166CC File Offset: 0x000148CC
		[JsonProperty("startTime")]
		public long StartTime { get; set; }

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x060043FA RID: 17402 RVA: 0x000166D5 File Offset: 0x000148D5
		// (set) Token: 0x060043FB RID: 17403 RVA: 0x000166DD File Offset: 0x000148DD
		[JsonProperty("finishTime")]
		public long FinishTime { get; set; }

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x060043FC RID: 17404 RVA: 0x000166E6 File Offset: 0x000148E6
		// (set) Token: 0x060043FD RID: 17405 RVA: 0x000166EE File Offset: 0x000148EE
		[JsonProperty("segment")]
		public string Segment { get; set; }
	}
}
