using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Application.GrandConfig.Scripts
{
	// Token: 0x02000BD1 RID: 3025
	public class GrandRemoteConfigRequest
	{
		// Token: 0x170013AE RID: 5038
		// (get) Token: 0x0600688D RID: 26765 RVA: 0x00021D5B File Offset: 0x0001FF5B
		// (set) Token: 0x0600688E RID: 26766 RVA: 0x00021D63 File Offset: 0x0001FF63
		[JsonProperty("config_name")]
		public string ConfigName { get; set; }

		// Token: 0x170013AF RID: 5039
		// (get) Token: 0x0600688F RID: 26767 RVA: 0x00021D6C File Offset: 0x0001FF6C
		// (set) Token: 0x06006890 RID: 26768 RVA: 0x00021D74 File Offset: 0x0001FF74
		[JsonProperty("config_type")]
		public int ConfigType { get; set; }

		// Token: 0x170013B0 RID: 5040
		// (get) Token: 0x06006891 RID: 26769 RVA: 0x00021D7D File Offset: 0x0001FF7D
		// (set) Token: 0x06006892 RID: 26770 RVA: 0x00021D85 File Offset: 0x0001FF85
		[JsonProperty("progress")]
		public int Progress { get; set; }

		// Token: 0x06006893 RID: 26771 RVA: 0x00021D8E File Offset: 0x0001FF8E
		public override string ToString()
		{
			return null;
		}
	}
}
