using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000531 RID: 1329
	public class TeamHelpData
	{
		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x060027E5 RID: 10213 RVA: 0x0000D8B0 File Offset: 0x0000BAB0
		// (set) Token: 0x060027E6 RID: 10214 RVA: 0x0000D8B8 File Offset: 0x0000BAB8
		[JsonProperty("nick_name")]
		public string UserName { get; set; }

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x060027E7 RID: 10215 RVA: 0x0000D8C1 File Offset: 0x0000BAC1
		// (set) Token: 0x060027E8 RID: 10216 RVA: 0x0000D8C9 File Offset: 0x0000BAC9
		[JsonProperty("helper_user_public_id")]
		public string UserPublicId { get; set; }

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x060027E9 RID: 10217 RVA: 0x0000D8D2 File Offset: 0x0000BAD2
		// (set) Token: 0x060027EA RID: 10218 RVA: 0x0000D8DA File Offset: 0x0000BADA
		[JsonProperty("team_id")]
		public string TeamId { get; set; }

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x060027EB RID: 10219 RVA: 0x0000D8E3 File Offset: 0x0000BAE3
		// (set) Token: 0x060027EC RID: 10220 RVA: 0x0000D8EB File Offset: 0x0000BAEB
		[JsonProperty("message_id")]
		public string MessageId { get; set; }

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x060027ED RID: 10221 RVA: 0x0000D8F4 File Offset: 0x0000BAF4
		// (set) Token: 0x060027EE RID: 10222 RVA: 0x0000D8FC File Offset: 0x0000BAFC
		[JsonProperty("helper_image_id")]
		public string AvatarId { get; set; }

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x060027EF RID: 10223 RVA: 0x0000D905 File Offset: 0x0000BB05
		// (set) Token: 0x060027F0 RID: 10224 RVA: 0x0000D90D File Offset: 0x0000BB0D
		[JsonProperty("helper_image_url")]
		public string AvatarUrl { get; set; }

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x060027F1 RID: 10225 RVA: 0x0000D916 File Offset: 0x0000BB16
		// (set) Token: 0x060027F2 RID: 10226 RVA: 0x0000D91E File Offset: 0x0000BB1E
		[JsonProperty("helper_frame_id")]
		public string FrameId { get; set; }

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x060027F3 RID: 10227 RVA: 0x0000D927 File Offset: 0x0000BB27
		// (set) Token: 0x060027F4 RID: 10228 RVA: 0x0000D92F File Offset: 0x0000BB2F
		[JsonProperty("helper_name_style")]
		public string NameStyleId { get; set; }
	}
}
