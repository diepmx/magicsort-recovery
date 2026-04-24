using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.MagicPass.Scripts
{
	// Token: 0x020008EA RID: 2282
	public class MagicPassEventInfoResponse
	{
		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x06004B70 RID: 19312 RVA: 0x00018B8E File Offset: 0x00016D8E
		// (set) Token: 0x06004B71 RID: 19313 RVA: 0x00018B96 File Offset: 0x00016D96
		[JsonProperty("event_id")]
		public string EventId { get; set; }

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x06004B72 RID: 19314 RVA: 0x00018B9F File Offset: 0x00016D9F
		// (set) Token: 0x06004B73 RID: 19315 RVA: 0x00018BA7 File Offset: 0x00016DA7
		[JsonProperty("event_type")]
		public int EventType { get; set; }

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06004B74 RID: 19316 RVA: 0x00018BB0 File Offset: 0x00016DB0
		// (set) Token: 0x06004B75 RID: 19317 RVA: 0x00018BB8 File Offset: 0x00016DB8
		[JsonProperty("event_start_time")]
		public long StartTime { get; set; }

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x06004B76 RID: 19318 RVA: 0x00018BC1 File Offset: 0x00016DC1
		// (set) Token: 0x06004B77 RID: 19319 RVA: 0x00018BC9 File Offset: 0x00016DC9
		[JsonProperty("event_end_time")]
		public long FinishTime { get; set; }

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x06004B78 RID: 19320 RVA: 0x00018BD2 File Offset: 0x00016DD2
		// (set) Token: 0x06004B79 RID: 19321 RVA: 0x00018BDA File Offset: 0x00016DDA
		[JsonProperty("segment")]
		public string Segment { get; set; }

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x06004B7A RID: 19322 RVA: 0x00018BE3 File Offset: 0x00016DE3
		// (set) Token: 0x06004B7B RID: 19323 RVA: 0x00018BEB File Offset: 0x00016DEB
		[JsonProperty("is_finished")]
		public bool IsFinished { get; set; }

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x06004B7C RID: 19324 RVA: 0x00018BF4 File Offset: 0x00016DF4
		// (set) Token: 0x06004B7D RID: 19325 RVA: 0x00018BFC File Offset: 0x00016DFC
		[JsonProperty("is_claimed")]
		public bool IsClaimed { get; set; }

		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x06004B7E RID: 19326 RVA: 0x00018C05 File Offset: 0x00016E05
		// (set) Token: 0x06004B7F RID: 19327 RVA: 0x00018C0D File Offset: 0x00016E0D
		[JsonProperty("steps")]
		public List<MagicPassStepModel> Steps { get; set; }
	}
}
