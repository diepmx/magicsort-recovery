using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts
{
	// Token: 0x02000823 RID: 2083
	public class ChooseOneSpecialOfferResponse
	{
		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x060042E2 RID: 17122 RVA: 0x00016114 File Offset: 0x00014314
		// (set) Token: 0x060042E3 RID: 17123 RVA: 0x0001611C File Offset: 0x0001431C
		[JsonProperty("event_id")]
		public string EventId { get; set; }

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x060042E4 RID: 17124 RVA: 0x00016125 File Offset: 0x00014325
		// (set) Token: 0x060042E5 RID: 17125 RVA: 0x0001612D File Offset: 0x0001432D
		[JsonProperty("event_start_time")]
		public long StartTime { get; set; }

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x060042E6 RID: 17126 RVA: 0x00016136 File Offset: 0x00014336
		// (set) Token: 0x060042E7 RID: 17127 RVA: 0x0001613E File Offset: 0x0001433E
		[JsonProperty("event_end_time")]
		public long FinishTime { get; set; }

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x060042E8 RID: 17128 RVA: 0x00016147 File Offset: 0x00014347
		// (set) Token: 0x060042E9 RID: 17129 RVA: 0x0001614F File Offset: 0x0001434F
		[JsonProperty("is_finished")]
		public bool IsFinished { get; set; }

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x060042EA RID: 17130 RVA: 0x00016158 File Offset: 0x00014358
		// (set) Token: 0x060042EB RID: 17131 RVA: 0x00016160 File Offset: 0x00014360
		[JsonProperty("is_claimed")]
		public bool IsClaimed { get; set; }

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x060042EC RID: 17132 RVA: 0x00016169 File Offset: 0x00014369
		// (set) Token: 0x060042ED RID: 17133 RVA: 0x00016171 File Offset: 0x00014371
		[JsonProperty("segmented_offer_packages")]
		public List<SegmentedChooseOneOfferPackage> SegmentedChooseOneOfferPackages { get; set; }

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x060042EE RID: 17134 RVA: 0x0001617A File Offset: 0x0001437A
		// (set) Token: 0x060042EF RID: 17135 RVA: 0x00016182 File Offset: 0x00014382
		[JsonProperty("all_segmented_offer_package")]
		public SegmentedChooseOneOfferPackage SegmentedChooseOneCombinedPackage { get; set; }

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x060042F0 RID: 17136 RVA: 0x0001618B File Offset: 0x0001438B
		// (set) Token: 0x060042F1 RID: 17137 RVA: 0x00016193 File Offset: 0x00014393
		[JsonProperty("segment")]
		public string Segment { get; set; }
	}
}
