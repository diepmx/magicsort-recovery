using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.MagicPass.Scripts
{
	// Token: 0x020008EC RID: 2284
	public class MagicPassEventClaimRequestModel
	{
		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x06004B82 RID: 19330 RVA: 0x00018C26 File Offset: 0x00016E26
		// (set) Token: 0x06004B83 RID: 19331 RVA: 0x00018C2E File Offset: 0x00016E2E
		[JsonProperty("event_id")]
		public string EventId { get; set; }

		// Token: 0x04002B5A RID: 11098
		[JsonProperty("event_type")]
		public int EventType;
	}
}
