using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009DE RID: 2526
	public class FriendUserData
	{
		// Token: 0x17001001 RID: 4097
		// (get) Token: 0x06005578 RID: 21880 RVA: 0x0001BEC0 File Offset: 0x0001A0C0
		// (set) Token: 0x06005579 RID: 21881 RVA: 0x0001BEC8 File Offset: 0x0001A0C8
		[JsonProperty("friend_public_id")]
		public string FriendPublicId { get; set; }

		// Token: 0x17001002 RID: 4098
		// (get) Token: 0x0600557A RID: 21882 RVA: 0x0001BED1 File Offset: 0x0001A0D1
		// (set) Token: 0x0600557B RID: 21883 RVA: 0x0001BED9 File Offset: 0x0001A0D9
		[JsonProperty("friend_nick_name")]
		public string FriendNickName { get; set; }

		// Token: 0x17001003 RID: 4099
		// (get) Token: 0x0600557C RID: 21884 RVA: 0x0001BEE2 File Offset: 0x0001A0E2
		// (set) Token: 0x0600557D RID: 21885 RVA: 0x0001BEEA File Offset: 0x0001A0EA
		[JsonProperty("friend_image_url")]
		public string FriendImageUrl { get; set; }

		// Token: 0x17001004 RID: 4100
		// (get) Token: 0x0600557E RID: 21886 RVA: 0x0001BEF3 File Offset: 0x0001A0F3
		// (set) Token: 0x0600557F RID: 21887 RVA: 0x0001BEFB File Offset: 0x0001A0FB
		[JsonProperty("friend_image_id")]
		public string FriendImageId { get; set; }

		// Token: 0x17001005 RID: 4101
		// (get) Token: 0x06005580 RID: 21888 RVA: 0x0001BF04 File Offset: 0x0001A104
		// (set) Token: 0x06005581 RID: 21889 RVA: 0x0001BF0C File Offset: 0x0001A10C
		[JsonProperty("friend_progress")]
		public int FriendProgress { get; set; }

		// Token: 0x17001006 RID: 4102
		// (get) Token: 0x06005582 RID: 21890 RVA: 0x0001BF15 File Offset: 0x0001A115
		// (set) Token: 0x06005583 RID: 21891 RVA: 0x0001BF1D File Offset: 0x0001A11D
		[JsonProperty("friend_frame_id")]
		public string FriendFrameId { get; set; }

		// Token: 0x17001007 RID: 4103
		// (get) Token: 0x06005584 RID: 21892 RVA: 0x0001BF26 File Offset: 0x0001A126
		// (set) Token: 0x06005585 RID: 21893 RVA: 0x0001BF2E File Offset: 0x0001A12E
		[JsonProperty("friend_name_style")]
		public string FriendNameStyle { get; set; }

		// Token: 0x17001008 RID: 4104
		// (get) Token: 0x06005586 RID: 21894 RVA: 0x0001BF37 File Offset: 0x0001A137
		// (set) Token: 0x06005587 RID: 21895 RVA: 0x0001BF3F File Offset: 0x0001A13F
		[JsonProperty("friend_token_id")]
		public string FriendTokenId { get; set; }

		// Token: 0x17001009 RID: 4105
		// (get) Token: 0x06005588 RID: 21896 RVA: 0x0001BF48 File Offset: 0x0001A148
		// (set) Token: 0x06005589 RID: 21897 RVA: 0x0001BF50 File Offset: 0x0001A150
		[JsonProperty("friend_team_id")]
		public string FriendTeamId { get; set; }

		// Token: 0x1700100A RID: 4106
		// (get) Token: 0x0600558A RID: 21898 RVA: 0x0001BF59 File Offset: 0x0001A159
		// (set) Token: 0x0600558B RID: 21899 RVA: 0x0001BF61 File Offset: 0x0001A161
		[JsonProperty("friend_team_name")]
		public string FriendTeamName { get; set; }
	}
}
