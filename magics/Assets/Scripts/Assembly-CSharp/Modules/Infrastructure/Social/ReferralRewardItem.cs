using System;
using Newtonsoft.Json;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000E6 RID: 230
	public class ReferralRewardItem
	{
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x0000367D File Offset: 0x0000187D
		// (set) Token: 0x06000605 RID: 1541 RVA: 0x00003685 File Offset: 0x00001885
		[JsonProperty("referred_user_public_id")]
		public string ReferredUserPublicId { get; set; }

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x0000368E File Offset: 0x0000188E
		// (set) Token: 0x06000607 RID: 1543 RVA: 0x00003696 File Offset: 0x00001896
		[JsonProperty("referred_nick_name")]
		public string ReferredNickName { get; set; }

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x0000369F File Offset: 0x0000189F
		// (set) Token: 0x06000609 RID: 1545 RVA: 0x000036A7 File Offset: 0x000018A7
		[JsonProperty("referred_image_url")]
		public string ReferredImageUrl { get; set; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x000036B0 File Offset: 0x000018B0
		// (set) Token: 0x0600060B RID: 1547 RVA: 0x000036B8 File Offset: 0x000018B8
		[JsonProperty("referred_image_id")]
		public string ReferredImageId { get; set; }

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x000036C1 File Offset: 0x000018C1
		// (set) Token: 0x0600060D RID: 1549 RVA: 0x000036C9 File Offset: 0x000018C9
		[JsonProperty("referred_progress")]
		public int ReferredProgress { get; set; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x000036D2 File Offset: 0x000018D2
		// (set) Token: 0x0600060F RID: 1551 RVA: 0x000036DA File Offset: 0x000018DA
		[JsonProperty("referred_frame_id")]
		public string ReferredFrameId { get; set; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x000036E3 File Offset: 0x000018E3
		// (set) Token: 0x06000611 RID: 1553 RVA: 0x000036EB File Offset: 0x000018EB
		[JsonProperty("referred_name_style")]
		public string ReferredNameStyle { get; set; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x000036F4 File Offset: 0x000018F4
		// (set) Token: 0x06000613 RID: 1555 RVA: 0x000036FC File Offset: 0x000018FC
		[JsonProperty("status")]
		public int Status { get; set; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x00003705 File Offset: 0x00001905
		// (set) Token: 0x06000615 RID: 1557 RVA: 0x0000370D File Offset: 0x0000190D
		[JsonProperty("created_at")]
		public long CreatedAt { get; set; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x00003716 File Offset: 0x00001916
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x0000371E File Offset: 0x0000191E
		[JsonProperty("earned_at")]
		public long EarnedAt { get; set; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x00003727 File Offset: 0x00001927
		// (set) Token: 0x06000619 RID: 1561 RVA: 0x0000372F File Offset: 0x0000192F
		[JsonProperty("claimed_at")]
		public long ClaimedAt { get; set; }
	}
}
