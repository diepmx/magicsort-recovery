using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.PawTouchOffer.Scripts
{
	// Token: 0x020007BE RID: 1982
	public class GetPawTouchOfferResponse
	{
		// Token: 0x06003F3B RID: 16187 RVA: 0x00014D26 File Offset: 0x00012F26
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400240E RID: 9230
		[JsonProperty("event_id")]
		public string EventId;

		// Token: 0x0400240F RID: 9231
		[JsonProperty("event_type")]
		public int EventType;

		// Token: 0x04002410 RID: 9232
		[JsonProperty("segment")]
		public string Segment;

		// Token: 0x04002411 RID: 9233
		[JsonProperty("end_time")]
		public long EndDate;

		// Token: 0x04002412 RID: 9234
		[JsonProperty("segmented_offer_package")]
		public PawTouchOfferPackage OfferPackage;
	}
}
