using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000528 RID: 1320
	public class TeamCreateRequestModel
	{
		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x060027AE RID: 10158 RVA: 0x0000D6E1 File Offset: 0x0000B8E1
		// (set) Token: 0x060027AF RID: 10159 RVA: 0x0000D6E9 File Offset: 0x0000B8E9
		[JsonProperty("name")]
		public string Name { get; set; }

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x060027B0 RID: 10160 RVA: 0x0000D6F2 File Offset: 0x0000B8F2
		// (set) Token: 0x060027B1 RID: 10161 RVA: 0x0000D6FA File Offset: 0x0000B8FA
		[JsonProperty("badge")]
		public int Badge { get; set; }

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x060027B2 RID: 10162 RVA: 0x0000D703 File Offset: 0x0000B903
		// (set) Token: 0x060027B3 RID: 10163 RVA: 0x0000D70B File Offset: 0x0000B90B
		[JsonProperty("description")]
		public string Description { get; set; }

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x060027B4 RID: 10164 RVA: 0x0000D714 File Offset: 0x0000B914
		// (set) Token: 0x060027B5 RID: 10165 RVA: 0x0000D71C File Offset: 0x0000B91C
		[JsonProperty("level_requirement")]
		public int LevelRequirement { get; set; }

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x060027B6 RID: 10166 RVA: 0x0000D725 File Offset: 0x0000B925
		// (set) Token: 0x060027B7 RID: 10167 RVA: 0x0000D72D File Offset: 0x0000B92D
		[JsonProperty("is_open_team")]
		public bool IsOpen { get; set; }
	}
}
