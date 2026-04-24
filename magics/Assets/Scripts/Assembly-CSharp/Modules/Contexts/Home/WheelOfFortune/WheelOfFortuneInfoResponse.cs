using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.WheelOfFortune
{
	// Token: 0x0200049E RID: 1182
	public class WheelOfFortuneInfoResponse
	{
		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x0600210A RID: 8458 RVA: 0x0000B40B File Offset: 0x0000960B
		// (set) Token: 0x0600210B RID: 8459 RVA: 0x0000B413 File Offset: 0x00009613
		[JsonProperty("eventID")]
		public string EventId { get; set; }

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x0600210C RID: 8460 RVA: 0x0000B41C File Offset: 0x0000961C
		// (set) Token: 0x0600210D RID: 8461 RVA: 0x0000B424 File Offset: 0x00009624
		[JsonProperty("eventType")]
		public int TournamentType { get; set; }

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x0600210E RID: 8462 RVA: 0x0000B42D File Offset: 0x0000962D
		// (set) Token: 0x0600210F RID: 8463 RVA: 0x0000B435 File Offset: 0x00009635
		[JsonProperty("startTime")]
		public long StartTime { get; set; }

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06002110 RID: 8464 RVA: 0x0000B43E File Offset: 0x0000963E
		// (set) Token: 0x06002111 RID: 8465 RVA: 0x0000B446 File Offset: 0x00009646
		[JsonProperty("finishTime")]
		public long FinishTime { get; set; }

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06002112 RID: 8466 RVA: 0x0000B44F File Offset: 0x0000964F
		// (set) Token: 0x06002113 RID: 8467 RVA: 0x0000B457 File Offset: 0x00009657
		[JsonProperty("segment")]
		public string Segment { get; set; }

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06002114 RID: 8468 RVA: 0x0000B460 File Offset: 0x00009660
		// (set) Token: 0x06002115 RID: 8469 RVA: 0x0000B468 File Offset: 0x00009668
		[JsonProperty("stages")]
		public List<WheelOfFortuneRemoteStageModel> Stages { get; set; }
	}
}
