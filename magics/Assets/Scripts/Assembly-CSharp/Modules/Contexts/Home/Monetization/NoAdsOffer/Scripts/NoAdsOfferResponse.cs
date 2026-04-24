using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.NoAdsOffer.Scripts
{
	// Token: 0x020007E7 RID: 2023
	public class NoAdsOfferResponse
	{
		// Token: 0x06004085 RID: 16517 RVA: 0x00015349 File Offset: 0x00013549
		public bool IsActive()
		{
			return false;
		}

		// Token: 0x040024B9 RID: 9401
		[JsonProperty("eventID")]
		public string EventId;

		// Token: 0x040024BA RID: 9402
		[JsonProperty("startTime")]
		public long StartTime;

		// Token: 0x040024BB RID: 9403
		[JsonProperty("finishTime")]
		public long FinishTime;

		// Token: 0x040024BC RID: 9404
		[JsonProperty("eventType")]
		public int EventType;
	}
}
