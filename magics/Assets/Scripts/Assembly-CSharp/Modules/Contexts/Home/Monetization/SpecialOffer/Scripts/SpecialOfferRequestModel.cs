using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts
{
	// Token: 0x020007CA RID: 1994
	public class SpecialOfferRequestModel
	{
		// Token: 0x04002444 RID: 9284
		[JsonProperty("event_id")]
		public string EventId;

		// Token: 0x04002445 RID: 9285
		[JsonProperty("event_type")]
		public int EventType;

		// Token: 0x04002446 RID: 9286
		[JsonProperty("has_purchased")]
		public bool HasPurchased;
	}
}
