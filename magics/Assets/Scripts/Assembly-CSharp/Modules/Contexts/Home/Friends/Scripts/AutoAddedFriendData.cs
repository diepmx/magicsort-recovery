using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009E0 RID: 2528
	public class AutoAddedFriendData
	{
		// Token: 0x17001017 RID: 4119
		// (get) Token: 0x060055A6 RID: 21926 RVA: 0x0001C046 File Offset: 0x0001A246
		// (set) Token: 0x060055A7 RID: 21927 RVA: 0x0001C04E File Offset: 0x0001A24E
		[JsonProperty("friend_public_id")]
		public string FriendPublicId { get; set; }

		// Token: 0x17001018 RID: 4120
		// (get) Token: 0x060055A8 RID: 21928 RVA: 0x0001C057 File Offset: 0x0001A257
		// (set) Token: 0x060055A9 RID: 21929 RVA: 0x0001C05F File Offset: 0x0001A25F
		[JsonProperty("friend_nick_name")]
		public string FriendNickName { get; set; }

		// Token: 0x17001019 RID: 4121
		// (get) Token: 0x060055AA RID: 21930 RVA: 0x0001C068 File Offset: 0x0001A268
		// (set) Token: 0x060055AB RID: 21931 RVA: 0x0001C070 File Offset: 0x0001A270
		[JsonProperty("friend_image_url")]
		public string FriendImageUrl { get; set; }

		// Token: 0x1700101A RID: 4122
		// (get) Token: 0x060055AC RID: 21932 RVA: 0x0001C079 File Offset: 0x0001A279
		// (set) Token: 0x060055AD RID: 21933 RVA: 0x0001C081 File Offset: 0x0001A281
		[JsonProperty("friend_image_id")]
		public string FriendImageId { get; set; }

		// Token: 0x1700101B RID: 4123
		// (get) Token: 0x060055AE RID: 21934 RVA: 0x0001C08A File Offset: 0x0001A28A
		// (set) Token: 0x060055AF RID: 21935 RVA: 0x0001C092 File Offset: 0x0001A292
		[JsonProperty("friend_progress")]
		public int FriendProgress { get; set; }

		// Token: 0x1700101C RID: 4124
		// (get) Token: 0x060055B0 RID: 21936 RVA: 0x0001C09B File Offset: 0x0001A29B
		// (set) Token: 0x060055B1 RID: 21937 RVA: 0x0001C0A3 File Offset: 0x0001A2A3
		[JsonProperty("friend_frame_id")]
		public string FriendFrameId { get; set; }

		// Token: 0x1700101D RID: 4125
		// (get) Token: 0x060055B2 RID: 21938 RVA: 0x0001C0AC File Offset: 0x0001A2AC
		// (set) Token: 0x060055B3 RID: 21939 RVA: 0x0001C0B4 File Offset: 0x0001A2B4
		[JsonProperty("friend_name_style")]
		public string FriendNameStyle { get; set; }

		// Token: 0x1700101E RID: 4126
		// (get) Token: 0x060055B4 RID: 21940 RVA: 0x0001C0BD File Offset: 0x0001A2BD
		// (set) Token: 0x060055B5 RID: 21941 RVA: 0x0001C0C5 File Offset: 0x0001A2C5
		[JsonProperty("friend_token_id")]
		public string FriendTokenId { get; set; }

		// Token: 0x1700101F RID: 4127
		// (get) Token: 0x060055B6 RID: 21942 RVA: 0x0001C0CE File Offset: 0x0001A2CE
		// (set) Token: 0x060055B7 RID: 21943 RVA: 0x0001C0D6 File Offset: 0x0001A2D6
		[JsonProperty("friend_team_id")]
		public string FriendTeamId { get; set; }

		// Token: 0x17001020 RID: 4128
		// (get) Token: 0x060055B8 RID: 21944 RVA: 0x0001C0DF File Offset: 0x0001A2DF
		// (set) Token: 0x060055B9 RID: 21945 RVA: 0x0001C0E7 File Offset: 0x0001A2E7
		[JsonProperty("friend_team_name")]
		public string FriendTeamName { get; set; }

		// Token: 0x17001021 RID: 4129
		// (get) Token: 0x060055BA RID: 21946 RVA: 0x0001C0F0 File Offset: 0x0001A2F0
		// (set) Token: 0x060055BB RID: 21947 RVA: 0x0001C0F8 File Offset: 0x0001A2F8
		[JsonProperty("created_at")]
		public long CreatedAt { get; set; }
	}
}
