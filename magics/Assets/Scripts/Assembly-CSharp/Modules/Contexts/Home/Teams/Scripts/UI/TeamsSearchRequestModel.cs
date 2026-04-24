using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000526 RID: 1318
	public class TeamsSearchRequestModel
	{
		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x060027A8 RID: 10152 RVA: 0x0000D6AF File Offset: 0x0000B8AF
		// (set) Token: 0x060027A9 RID: 10153 RVA: 0x0000D6B7 File Offset: 0x0000B8B7
		[JsonProperty("keyword")]
		public string Keyword { get; set; }
	}
}
