using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.GrandConfig.Scripts
{
	// Token: 0x02000BD3 RID: 3027
	public class GrandRemoteDailyLevelsConfigRequest
	{
		// Token: 0x170013B4 RID: 5044
		// (get) Token: 0x0600689C RID: 26780 RVA: 0x00021DD4 File Offset: 0x0001FFD4
		// (set) Token: 0x0600689D RID: 26781 RVA: 0x00021DDC File Offset: 0x0001FFDC
		[JsonProperty("config_name")]
		public string ConfigName { get; set; }
	}
}
