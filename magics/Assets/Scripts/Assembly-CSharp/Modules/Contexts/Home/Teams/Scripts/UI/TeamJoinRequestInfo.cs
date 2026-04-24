using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000523 RID: 1315
	public class TeamJoinRequestInfo
	{
		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x0600278E RID: 10126 RVA: 0x0000D5DA File Offset: 0x0000B7DA
		// (set) Token: 0x0600278F RID: 10127 RVA: 0x0000D5E2 File Offset: 0x0000B7E2
		[JsonProperty("user_public_id")]
		public string Id { get; set; }

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06002790 RID: 10128 RVA: 0x0000D5EB File Offset: 0x0000B7EB
		// (set) Token: 0x06002791 RID: 10129 RVA: 0x0000D5F3 File Offset: 0x0000B7F3
		[JsonProperty("team_id")]
		public string TeamId { get; set; }

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06002792 RID: 10130 RVA: 0x0000D5FC File Offset: 0x0000B7FC
		// (set) Token: 0x06002793 RID: 10131 RVA: 0x0000D604 File Offset: 0x0000B804
		[JsonProperty("image_url")]
		public string AvatarUrl { get; set; }

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06002794 RID: 10132 RVA: 0x0000D60D File Offset: 0x0000B80D
		// (set) Token: 0x06002795 RID: 10133 RVA: 0x0000D615 File Offset: 0x0000B815
		[JsonProperty("image_id")]
		public string AvatarId { get; set; }

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06002796 RID: 10134 RVA: 0x0000D61E File Offset: 0x0000B81E
		// (set) Token: 0x06002797 RID: 10135 RVA: 0x0000D626 File Offset: 0x0000B826
		[JsonProperty("nick_name")]
		public string Name { get; set; }

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06002798 RID: 10136 RVA: 0x0000D62F File Offset: 0x0000B82F
		// (set) Token: 0x06002799 RID: 10137 RVA: 0x0000D637 File Offset: 0x0000B837
		[JsonProperty("level")]
		public int Level { get; set; }

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x0600279A RID: 10138 RVA: 0x0000D640 File Offset: 0x0000B840
		// (set) Token: 0x0600279B RID: 10139 RVA: 0x0000D648 File Offset: 0x0000B848
		[JsonProperty("frame_id")]
		public string FrameId { get; set; }

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x0600279C RID: 10140 RVA: 0x0000D651 File Offset: 0x0000B851
		// (set) Token: 0x0600279D RID: 10141 RVA: 0x0000D659 File Offset: 0x0000B859
		[JsonProperty("name_style")]
		public string NameStyleId { get; set; }
	}
}
