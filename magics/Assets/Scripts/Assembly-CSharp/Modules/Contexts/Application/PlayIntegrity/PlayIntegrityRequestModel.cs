using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.PlayIntegrity
{
	// Token: 0x02000B93 RID: 2963
	[Serializable]
	public class PlayIntegrityRequestModel
	{
		// Token: 0x170012EA RID: 4842
		// (get) Token: 0x06006550 RID: 25936 RVA: 0x00020D8C File Offset: 0x0001EF8C
		// (set) Token: 0x06006551 RID: 25937 RVA: 0x00020D94 File Offset: 0x0001EF94
		[JsonProperty("play_integrity_token")]
		public string Token { get; set; }

		// Token: 0x170012EB RID: 4843
		// (get) Token: 0x06006552 RID: 25938 RVA: 0x00020D9D File Offset: 0x0001EF9D
		// (set) Token: 0x06006553 RID: 25939 RVA: 0x00020DA5 File Offset: 0x0001EFA5
		[JsonProperty("user_id")]
		public string UserId { get; set; }
	}
}
