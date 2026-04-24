using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000E7 RID: 231
	public class InviteDataResponse : ReferralWebResponse
	{
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x00003740 File Offset: 0x00001940
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x00003748 File Offset: 0x00001948
		[JsonProperty("invite_link")]
		public string InviteLink { get; set; }

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x00003751 File Offset: 0x00001951
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x00003759 File Offset: 0x00001959
		[JsonProperty("rewards")]
		public List<ReferralRewardItem> Rewards { get; set; }
	}
}
