using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Monetization.WelcomeBack.Scripts
{
	// Token: 0x0200076C RID: 1900
	public class ClaimWelcomeBackRequest
	{
		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x06003BEA RID: 15338 RVA: 0x00013BA5 File Offset: 0x00011DA5
		// (set) Token: 0x06003BEB RID: 15339 RVA: 0x00013BAD File Offset: 0x00011DAD
		[JsonProperty("welcome_back_id")]
		public string WelcomeBackId { get; set; }
	}
}
