using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Collection.Scripts
{
	// Token: 0x02000A7A RID: 2682
	public class CollectionResponseModel
	{
		// Token: 0x04003419 RID: 13337
		[JsonProperty("eventID")]
		public string EventId;

		// Token: 0x0400341A RID: 13338
		[JsonProperty("eventType")]
		public int EventType;

		// Token: 0x0400341B RID: 13339
		[JsonProperty("startTime")]
		public long StartTime;

		// Token: 0x0400341C RID: 13340
		[JsonProperty("finishTime")]
		public long FinishTime;

		// Token: 0x0400341D RID: 13341
		[JsonProperty("segment")]
		public string Segment;

		// Token: 0x0400341E RID: 13342
		[JsonProperty("eventName")]
		public string CollectionId;
	}
}
