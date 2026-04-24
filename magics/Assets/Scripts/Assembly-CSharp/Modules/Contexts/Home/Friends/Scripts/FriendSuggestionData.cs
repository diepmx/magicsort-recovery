using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009DF RID: 2527
	public class FriendSuggestionData
	{
		// Token: 0x1700100B RID: 4107
		// (get) Token: 0x0600558D RID: 21901 RVA: 0x0001BF72 File Offset: 0x0001A172
		// (set) Token: 0x0600558E RID: 21902 RVA: 0x0001BF7A File Offset: 0x0001A17A
		[JsonProperty("user_public_id")]
		public string UserPublicId { get; set; }

		// Token: 0x1700100C RID: 4108
		// (get) Token: 0x0600558F RID: 21903 RVA: 0x0001BF83 File Offset: 0x0001A183
		// (set) Token: 0x06005590 RID: 21904 RVA: 0x0001BF8B File Offset: 0x0001A18B
		[JsonProperty("nickname")]
		public string Nickname { get; set; }

		// Token: 0x1700100D RID: 4109
		// (get) Token: 0x06005591 RID: 21905 RVA: 0x0001BF94 File Offset: 0x0001A194
		// (set) Token: 0x06005592 RID: 21906 RVA: 0x0001BF9C File Offset: 0x0001A19C
		[JsonProperty("image_url")]
		public string ImageUrl { get; set; }

		// Token: 0x1700100E RID: 4110
		// (get) Token: 0x06005593 RID: 21907 RVA: 0x0001BFA5 File Offset: 0x0001A1A5
		// (set) Token: 0x06005594 RID: 21908 RVA: 0x0001BFAD File Offset: 0x0001A1AD
		[JsonProperty("image_id")]
		public string ImageId { get; set; }

		// Token: 0x1700100F RID: 4111
		// (get) Token: 0x06005595 RID: 21909 RVA: 0x0001BFB6 File Offset: 0x0001A1B6
		// (set) Token: 0x06005596 RID: 21910 RVA: 0x0001BFBE File Offset: 0x0001A1BE
		[JsonProperty("progress")]
		public int Progress { get; set; }

		// Token: 0x17001010 RID: 4112
		// (get) Token: 0x06005597 RID: 21911 RVA: 0x0001BFC7 File Offset: 0x0001A1C7
		// (set) Token: 0x06005598 RID: 21912 RVA: 0x0001BFCF File Offset: 0x0001A1CF
		[JsonProperty("frame_id")]
		public string FrameId { get; set; }

		// Token: 0x17001011 RID: 4113
		// (get) Token: 0x06005599 RID: 21913 RVA: 0x0001BFD8 File Offset: 0x0001A1D8
		// (set) Token: 0x0600559A RID: 21914 RVA: 0x0001BFE0 File Offset: 0x0001A1E0
		[JsonProperty("name_style")]
		public string NameStyle { get; set; }

		// Token: 0x17001012 RID: 4114
		// (get) Token: 0x0600559B RID: 21915 RVA: 0x0001BFE9 File Offset: 0x0001A1E9
		// (set) Token: 0x0600559C RID: 21916 RVA: 0x0001BFF1 File Offset: 0x0001A1F1
		[JsonProperty("token_id")]
		public string TokenId { get; set; }

		// Token: 0x17001013 RID: 4115
		// (get) Token: 0x0600559D RID: 21917 RVA: 0x0001BFFA File Offset: 0x0001A1FA
		// (set) Token: 0x0600559E RID: 21918 RVA: 0x0001C002 File Offset: 0x0001A202
		[JsonProperty("team_id")]
		public string TeamId { get; set; }

		// Token: 0x17001014 RID: 4116
		// (get) Token: 0x0600559F RID: 21919 RVA: 0x0001C00B File Offset: 0x0001A20B
		// (set) Token: 0x060055A0 RID: 21920 RVA: 0x0001C013 File Offset: 0x0001A213
		[JsonProperty("team_name")]
		public string TeamName { get; set; }

		// Token: 0x17001015 RID: 4117
		// (get) Token: 0x060055A1 RID: 21921 RVA: 0x0001C01C File Offset: 0x0001A21C
		// (set) Token: 0x060055A2 RID: 21922 RVA: 0x0001C024 File Offset: 0x0001A224
		[JsonProperty("suggestion_reason")]
		public string SuggestionReason { get; set; }

		// Token: 0x17001016 RID: 4118
		// (get) Token: 0x060055A3 RID: 21923 RVA: 0x0001C02D File Offset: 0x0001A22D
		// (set) Token: 0x060055A4 RID: 21924 RVA: 0x0001C035 File Offset: 0x0001A235
		[JsonProperty("mutual_friend_count")]
		public int MutualFriendCount { get; set; }
	}
}
