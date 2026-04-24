using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.PawTouchOffer.Scripts
{
	// Token: 0x020007BD RID: 1981
	public class GetPawTouchOfferRequest
	{
		// Token: 0x06003F39 RID: 16185 RVA: 0x00014D1B File Offset: 0x00012F1B
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400240D RID: 9229
		[JsonProperty("event_type")]
		public int EventType;
	}
}
