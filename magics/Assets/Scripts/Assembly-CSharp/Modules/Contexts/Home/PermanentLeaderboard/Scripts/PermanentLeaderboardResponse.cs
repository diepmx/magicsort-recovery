using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts
{
	// Token: 0x02000756 RID: 1878
	public class PermanentLeaderboardResponse
	{
		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06003B1B RID: 15131 RVA: 0x0001383E File Offset: 0x00011A3E
		// (set) Token: 0x06003B1C RID: 15132 RVA: 0x00013846 File Offset: 0x00011A46
		[JsonProperty("p")]
		public List<PermanentLeaderboardPlayerResponse> Players { get; set; }

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x06003B1D RID: 15133 RVA: 0x0001384F File Offset: 0x00011A4F
		// (set) Token: 0x06003B1E RID: 15134 RVA: 0x00013857 File Offset: 0x00011A57
		[JsonProperty("cP")]
		public List<PermanentLeaderboardPlayerResponse> CountryPlayers { get; set; }

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x06003B1F RID: 15135 RVA: 0x00013860 File Offset: 0x00011A60
		// (set) Token: 0x06003B20 RID: 15136 RVA: 0x00013868 File Offset: 0x00011A68
		[JsonProperty("c")]
		public string Country { get; set; }
	}
}
