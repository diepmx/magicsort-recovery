using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.Compensation.Scripts
{
	// Token: 0x02000817 RID: 2071
	public class ClaimCompensationResponse
	{
		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x06004280 RID: 17024 RVA: 0x00015EF5 File Offset: 0x000140F5
		// (set) Token: 0x06004281 RID: 17025 RVA: 0x00015EFD File Offset: 0x000140FD
		[JsonProperty("compensation_id")]
		public string CompensationId { get; set; }
	}
}
