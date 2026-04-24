using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.PawTouchOffer.Scripts
{
	// Token: 0x020007BF RID: 1983
	public class ClaimPawTouchOfferRequest
	{
		// Token: 0x06003F3D RID: 16189 RVA: 0x00014D31 File Offset: 0x00012F31
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04002413 RID: 9235
		[JsonProperty("event_id")]
		public string EventId;

		// Token: 0x04002414 RID: 9236
		[JsonProperty("is_purchased")]
		public bool IsPurchased;
	}
}
