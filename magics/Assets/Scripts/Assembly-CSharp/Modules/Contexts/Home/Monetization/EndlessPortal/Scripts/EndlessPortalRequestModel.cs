using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts
{
	// Token: 0x020007F9 RID: 2041
	public class EndlessPortalRequestModel
	{
		// Token: 0x040024FA RID: 9466
		[JsonProperty("event_id")]
		public string EventId;

		// Token: 0x040024FB RID: 9467
		[JsonProperty("event_type")]
		public int EventType;
	}
}
