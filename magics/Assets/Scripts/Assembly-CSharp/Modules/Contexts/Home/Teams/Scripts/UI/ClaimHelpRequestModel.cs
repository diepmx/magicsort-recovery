using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000534 RID: 1332
	public class ClaimHelpRequestModel
	{
		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x060027FE RID: 10238 RVA: 0x0000D983 File Offset: 0x0000BB83
		// (set) Token: 0x060027FF RID: 10239 RVA: 0x0000D98B File Offset: 0x0000BB8B
		[JsonProperty("helps")]
		public List<ClaimHelpRequestData> ClaimedHelps { get; set; }
	}
}
