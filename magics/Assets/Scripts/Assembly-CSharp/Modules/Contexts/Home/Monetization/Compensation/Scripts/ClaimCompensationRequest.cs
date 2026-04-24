using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.Compensation.Scripts
{
	// Token: 0x02000816 RID: 2070
	public class ClaimCompensationRequest
	{
		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x0600427D RID: 17021 RVA: 0x00015EDC File Offset: 0x000140DC
		// (set) Token: 0x0600427E RID: 17022 RVA: 0x00015EE4 File Offset: 0x000140E4
		[JsonProperty("compensation_id")]
		public string CompensationId { get; set; }
	}
}
