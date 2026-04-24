using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008D3 RID: 2259
	public class MagicStreakGaeResponseModel
	{
		// Token: 0x04002ABE RID: 10942
		[JsonProperty("eventID")]
		public string EventId;

		// Token: 0x04002ABF RID: 10943
		[JsonProperty("eventType")]
		public int EventType;

		// Token: 0x04002AC0 RID: 10944
		[JsonProperty("startTime")]
		public long StartTime;

		// Token: 0x04002AC1 RID: 10945
		[JsonProperty("finishTime")]
		public long FinishTime;

		// Token: 0x04002AC2 RID: 10946
		[JsonProperty("segment")]
		public string Segment;
	}
}
