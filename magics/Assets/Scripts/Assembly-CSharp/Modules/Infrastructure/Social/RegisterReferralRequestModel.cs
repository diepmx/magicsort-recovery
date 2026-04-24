using System;
using Newtonsoft.Json;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000E5 RID: 229
	public class RegisterReferralRequestModel
	{
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x00003664 File Offset: 0x00001864
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x0000366C File Offset: 0x0000186C
		[JsonProperty("referrer_public_id")]
		public string ReferrerPublicId { get; set; }
	}
}
