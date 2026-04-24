using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts
{
	// Token: 0x0200097F RID: 2431
	public class JetpackRaceWithStageResponseUserModel
	{
		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x0600513D RID: 20797 RVA: 0x0001A80B File Offset: 0x00018A0B
		// (set) Token: 0x0600513E RID: 20798 RVA: 0x0001A813 File Offset: 0x00018A13
		[JsonProperty("publicId")]
		public string PublicID { get; set; }

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x0600513F RID: 20799 RVA: 0x0001A81C File Offset: 0x00018A1C
		// (set) Token: 0x06005140 RID: 20800 RVA: 0x0001A824 File Offset: 0x00018A24
		[JsonProperty("nickName")]
		public string Nickname { get; set; }

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x06005141 RID: 20801 RVA: 0x0001A82D File Offset: 0x00018A2D
		// (set) Token: 0x06005142 RID: 20802 RVA: 0x0001A835 File Offset: 0x00018A35
		[JsonProperty("score")]
		public int Score { get; set; }

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x06005143 RID: 20803 RVA: 0x0001A83E File Offset: 0x00018A3E
		// (set) Token: 0x06005144 RID: 20804 RVA: 0x0001A846 File Offset: 0x00018A46
		[JsonProperty("rank")]
		public int Rank { get; set; }

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x06005145 RID: 20805 RVA: 0x0001A84F File Offset: 0x00018A4F
		// (set) Token: 0x06005146 RID: 20806 RVA: 0x0001A857 File Offset: 0x00018A57
		[JsonProperty("isMe")]
		public bool IsMe { get; set; }

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x06005147 RID: 20807 RVA: 0x0001A860 File Offset: 0x00018A60
		// (set) Token: 0x06005148 RID: 20808 RVA: 0x0001A868 File Offset: 0x00018A68
		[JsonProperty("isBot")]
		public bool IsBot { get; set; }

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x06005149 RID: 20809 RVA: 0x0001A871 File Offset: 0x00018A71
		// (set) Token: 0x0600514A RID: 20810 RVA: 0x0001A879 File Offset: 0x00018A79
		[JsonProperty("imageUrl")]
		public string ImageUrl { get; set; }

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x0600514B RID: 20811 RVA: 0x0001A882 File Offset: 0x00018A82
		// (set) Token: 0x0600514C RID: 20812 RVA: 0x0001A88A File Offset: 0x00018A8A
		[JsonProperty("imageId")]
		public string ImageID { get; set; }
	}
}
