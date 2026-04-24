using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.JetpackRace.Scripts
{
	// Token: 0x020009A6 RID: 2470
	[Serializable]
	public class JetpackRaceConfigModel
	{
		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x060052F8 RID: 21240 RVA: 0x0001B0AA File Offset: 0x000192AA
		// (set) Token: 0x060052F9 RID: 21241 RVA: 0x0001B0B2 File Offset: 0x000192B2
		public bool IsEnabled { get; set; }

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x060052FA RID: 21242 RVA: 0x0001B0BB File Offset: 0x000192BB
		// (set) Token: 0x060052FB RID: 21243 RVA: 0x0001B0C3 File Offset: 0x000192C3
		public int EventType { get; set; }

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x060052FC RID: 21244 RVA: 0x0001B0CC File Offset: 0x000192CC
		// (set) Token: 0x060052FD RID: 21245 RVA: 0x0001B0D4 File Offset: 0x000192D4
		public int FirstLevelToShow { get; set; }

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x060052FE RID: 21246 RVA: 0x0001B0DD File Offset: 0x000192DD
		// (set) Token: 0x060052FF RID: 21247 RVA: 0x0001B0E5 File Offset: 0x000192E5
		public List<RewardModel> RewardModels { get; set; }

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x06005300 RID: 21248 RVA: 0x0001B0EE File Offset: 0x000192EE
		// (set) Token: 0x06005301 RID: 21249 RVA: 0x0001B0F6 File Offset: 0x000192F6
		public List<RewardModel> RewardModelsWithCollection { get; set; }
	}
}
