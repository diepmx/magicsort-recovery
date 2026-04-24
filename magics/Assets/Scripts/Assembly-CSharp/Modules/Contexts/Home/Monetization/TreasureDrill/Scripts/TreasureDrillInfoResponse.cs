using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts
{
	// Token: 0x02000792 RID: 1938
	public class TreasureDrillInfoResponse
	{
		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x06003D55 RID: 15701 RVA: 0x0001432A File Offset: 0x0001252A
		// (set) Token: 0x06003D56 RID: 15702 RVA: 0x00014332 File Offset: 0x00012532
		[JsonProperty("eventID")]
		public string EventId { get; set; }

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x06003D57 RID: 15703 RVA: 0x0001433B File Offset: 0x0001253B
		// (set) Token: 0x06003D58 RID: 15704 RVA: 0x00014343 File Offset: 0x00012543
		[JsonProperty("eventType")]
		public int TournamentType { get; set; }

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x06003D59 RID: 15705 RVA: 0x0001434C File Offset: 0x0001254C
		// (set) Token: 0x06003D5A RID: 15706 RVA: 0x00014354 File Offset: 0x00012554
		[JsonProperty("startTime")]
		public long StartTime { get; set; }

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x06003D5B RID: 15707 RVA: 0x0001435D File Offset: 0x0001255D
		// (set) Token: 0x06003D5C RID: 15708 RVA: 0x00014365 File Offset: 0x00012565
		[JsonProperty("finishTime")]
		public long FinishTime { get; set; }

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x06003D5D RID: 15709 RVA: 0x0001436E File Offset: 0x0001256E
		// (set) Token: 0x06003D5E RID: 15710 RVA: 0x00014376 File Offset: 0x00012576
		[JsonProperty("segment")]
		public string Segment { get; set; }

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x06003D5F RID: 15711 RVA: 0x0001437F File Offset: 0x0001257F
		// (set) Token: 0x06003D60 RID: 15712 RVA: 0x00014387 File Offset: 0x00012587
		[JsonProperty("stages")]
		public List<TreasureDrillRemoteStepModel> Steps { get; set; }
	}
}
