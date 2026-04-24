using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts
{
	// Token: 0x02000822 RID: 2082
	public class ChooseOneSpecialOfferRequestModel
	{
		// Token: 0x04002601 RID: 9729
		[JsonProperty("event_id")]
		public string EventId;

		// Token: 0x04002602 RID: 9730
		[JsonProperty("event_type")]
		public int EventType;
	}
}
