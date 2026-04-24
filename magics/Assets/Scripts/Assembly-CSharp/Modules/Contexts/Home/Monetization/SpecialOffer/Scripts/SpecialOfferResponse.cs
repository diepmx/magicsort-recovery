using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts
{
	// Token: 0x020007CB RID: 1995
	public class SpecialOfferResponse
	{
		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x06003FAB RID: 16299 RVA: 0x00014F52 File Offset: 0x00013152
		// (set) Token: 0x06003FAC RID: 16300 RVA: 0x00014F5A File Offset: 0x0001315A
		[JsonProperty("ui_type")]
		public int PopupType { get; set; }

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x06003FAD RID: 16301 RVA: 0x00014F63 File Offset: 0x00013163
		// (set) Token: 0x06003FAE RID: 16302 RVA: 0x00014F6B File Offset: 0x0001316B
		[JsonProperty("segment")]
		public string Segment { get; set; }

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x06003FAF RID: 16303 RVA: 0x00014F74 File Offset: 0x00013174
		// (set) Token: 0x06003FB0 RID: 16304 RVA: 0x00014F7C File Offset: 0x0001317C
		[JsonProperty("theme_type")]
		public SpecialOfferThemeTpye ThemeType { get; set; }

		// Token: 0x04002447 RID: 9287
		[JsonProperty("event_id")]
		public string EventId;

		// Token: 0x04002448 RID: 9288
		[JsonProperty("event_start_time")]
		public long StartTime;

		// Token: 0x04002449 RID: 9289
		[JsonProperty("event_end_time")]
		public long FinishTime;

		// Token: 0x0400244A RID: 9290
		[JsonProperty("is_finished")]
		public bool IsFinished;

		// Token: 0x0400244B RID: 9291
		[JsonProperty("is_claimed")]
		public bool IsClaimed;

		// Token: 0x0400244C RID: 9292
		[JsonProperty("segmented_offer_package")]
		public SegmentedOfferPackage SegmentedOfferPackage;
	}
}
