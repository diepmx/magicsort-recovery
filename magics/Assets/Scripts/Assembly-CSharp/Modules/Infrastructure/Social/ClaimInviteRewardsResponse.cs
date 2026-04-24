using System;
using Newtonsoft.Json;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000E8 RID: 232
	public class ClaimInviteRewardsResponse : ReferralWebResponse
	{
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x0000376A File Offset: 0x0000196A
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x00003772 File Offset: 0x00001972
		[JsonProperty("claimed_count")]
		public int ClaimedCount { get; set; }
	}
}
