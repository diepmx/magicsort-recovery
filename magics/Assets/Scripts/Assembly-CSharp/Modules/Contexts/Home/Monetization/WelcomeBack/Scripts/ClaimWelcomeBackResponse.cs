using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.WelcomeBack.Scripts
{
	// Token: 0x0200076D RID: 1901
	public class ClaimWelcomeBackResponse
	{
		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06003BED RID: 15341 RVA: 0x00013BBE File Offset: 0x00011DBE
		// (set) Token: 0x06003BEE RID: 15342 RVA: 0x00013BC6 File Offset: 0x00011DC6
		[JsonProperty("welcome_back_id")]
		public string WelcomeBackId { get; set; }
	}
}
