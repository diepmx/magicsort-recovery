using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009DC RID: 2524
	public class FriendRequestData
	{
		// Token: 0x17000FF6 RID: 4086
		// (get) Token: 0x06005560 RID: 21856 RVA: 0x0001BDF5 File Offset: 0x00019FF5
		// (set) Token: 0x06005561 RID: 21857 RVA: 0x0001BDFD File Offset: 0x00019FFD
		[JsonProperty("target_user_public_id")]
		public string ToUserPublicId { get; set; }

		// Token: 0x17000FF7 RID: 4087
		// (get) Token: 0x06005562 RID: 21858 RVA: 0x0001BE06 File Offset: 0x0001A006
		// (set) Token: 0x06005563 RID: 21859 RVA: 0x0001BE0E File Offset: 0x0001A00E
		[JsonProperty("friend_public_id")]
		public string FromUserPublicId { get; set; }

		// Token: 0x17000FF8 RID: 4088
		// (get) Token: 0x06005564 RID: 21860 RVA: 0x0001BE17 File Offset: 0x0001A017
		// (set) Token: 0x06005565 RID: 21861 RVA: 0x0001BE1F File Offset: 0x0001A01F
		[JsonProperty("friend_nick_name")]
		public string FromNickName { get; set; }

		// Token: 0x17000FF9 RID: 4089
		// (get) Token: 0x06005566 RID: 21862 RVA: 0x0001BE28 File Offset: 0x0001A028
		// (set) Token: 0x06005567 RID: 21863 RVA: 0x0001BE30 File Offset: 0x0001A030
		[JsonProperty("friend_image_url")]
		public string FromImageUrl { get; set; }

		// Token: 0x17000FFA RID: 4090
		// (get) Token: 0x06005568 RID: 21864 RVA: 0x0001BE39 File Offset: 0x0001A039
		// (set) Token: 0x06005569 RID: 21865 RVA: 0x0001BE41 File Offset: 0x0001A041
		[JsonProperty("friend_image_id")]
		public string FromImageId { get; set; }

		// Token: 0x17000FFB RID: 4091
		// (get) Token: 0x0600556A RID: 21866 RVA: 0x0001BE4A File Offset: 0x0001A04A
		// (set) Token: 0x0600556B RID: 21867 RVA: 0x0001BE52 File Offset: 0x0001A052
		[JsonProperty("friend_progress")]
		public int FromProgress { get; set; }

		// Token: 0x17000FFC RID: 4092
		// (get) Token: 0x0600556C RID: 21868 RVA: 0x0001BE5B File Offset: 0x0001A05B
		// (set) Token: 0x0600556D RID: 21869 RVA: 0x0001BE63 File Offset: 0x0001A063
		[JsonProperty("friend_frame_id")]
		public string FromFrameId { get; set; }

		// Token: 0x17000FFD RID: 4093
		// (get) Token: 0x0600556E RID: 21870 RVA: 0x0001BE6C File Offset: 0x0001A06C
		// (set) Token: 0x0600556F RID: 21871 RVA: 0x0001BE74 File Offset: 0x0001A074
		[JsonProperty("friend_name_style")]
		public string FromNameStyle { get; set; }

		// Token: 0x17000FFE RID: 4094
		// (get) Token: 0x06005570 RID: 21872 RVA: 0x0001BE7D File Offset: 0x0001A07D
		// (set) Token: 0x06005571 RID: 21873 RVA: 0x0001BE85 File Offset: 0x0001A085
		[JsonProperty("friend_token_id")]
		public string FromTokenId { get; set; }

		// Token: 0x17000FFF RID: 4095
		// (get) Token: 0x06005572 RID: 21874 RVA: 0x0001BE8E File Offset: 0x0001A08E
		// (set) Token: 0x06005573 RID: 21875 RVA: 0x0001BE96 File Offset: 0x0001A096
		[JsonProperty("friend_team_name")]
		public string FromTeamName { get; set; }
	}
}
