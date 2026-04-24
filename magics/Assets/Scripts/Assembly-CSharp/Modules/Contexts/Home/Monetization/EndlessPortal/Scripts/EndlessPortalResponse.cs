using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts
{
	// Token: 0x020007FA RID: 2042
	public class EndlessPortalResponse
	{
		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x060040F0 RID: 16624 RVA: 0x00015534 File Offset: 0x00013734
		// (set) Token: 0x060040F1 RID: 16625 RVA: 0x0001553C File Offset: 0x0001373C
		[JsonProperty("steps")]
		public List<EndlessPortalRewardStepModel> Steps { get; set; }

		// Token: 0x040024FC RID: 9468
		[JsonProperty("event_id")]
		public string EventId;

		// Token: 0x040024FD RID: 9469
		[JsonProperty("event_start_time")]
		public long StartTime;

		// Token: 0x040024FE RID: 9470
		[JsonProperty("event_end_time")]
		public long FinishTime;

		// Token: 0x040024FF RID: 9471
		[JsonProperty("is_finished")]
		public bool IsFinished;

		// Token: 0x04002500 RID: 9472
		[JsonProperty("segment")]
		public string Segment;
	}
}
