using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Inventory.Scripts;

namespace Modules.Contexts.Application.Reward.Scripts
{
	// Token: 0x02000B8B RID: 2955
	[Serializable]
	public class RewardModel
	{
		// Token: 0x170012E3 RID: 4835
		// (get) Token: 0x0600650E RID: 25870 RVA: 0x00020C71 File Offset: 0x0001EE71
		// (set) Token: 0x0600650F RID: 25871 RVA: 0x00020C79 File Offset: 0x0001EE79
		public CurrencyType CurrencyType { get; set; }

		// Token: 0x170012E4 RID: 4836
		// (get) Token: 0x06006510 RID: 25872 RVA: 0x00020C82 File Offset: 0x0001EE82
		// (set) Token: 0x06006511 RID: 25873 RVA: 0x00020C8A File Offset: 0x0001EE8A
		public int Amount { get; set; }

		// Token: 0x170012E5 RID: 4837
		// (get) Token: 0x06006512 RID: 25874 RVA: 0x00020C93 File Offset: 0x0001EE93
		// (set) Token: 0x06006513 RID: 25875 RVA: 0x00020C9B File Offset: 0x0001EE9B
		public TimeSpan TimeSpan { get; set; }

		// Token: 0x170012E6 RID: 4838
		// (get) Token: 0x06006514 RID: 25876 RVA: 0x00020CA4 File Offset: 0x0001EEA4
		// (set) Token: 0x06006515 RID: 25877 RVA: 0x00020CAC File Offset: 0x0001EEAC
		public List<RewardModel> Rewards { get; set; }

		// Token: 0x170012E7 RID: 4839
		// (get) Token: 0x06006516 RID: 25878 RVA: 0x00020CB5 File Offset: 0x0001EEB5
		// (set) Token: 0x06006517 RID: 25879 RVA: 0x00020CBD File Offset: 0x0001EEBD
		public int ChestType { get; set; }

		// Token: 0x170012E8 RID: 4840
		// (get) Token: 0x06006518 RID: 25880 RVA: 0x00020CC6 File Offset: 0x0001EEC6
		// (set) Token: 0x06006519 RID: 25881 RVA: 0x00020CCE File Offset: 0x0001EECE
		public int CollectionPackType { get; set; }

		// Token: 0x170012E9 RID: 4841
		// (get) Token: 0x0600651A RID: 25882 RVA: 0x00020CD7 File Offset: 0x0001EED7
		// (set) Token: 0x0600651B RID: 25883 RVA: 0x00020CDF File Offset: 0x0001EEDF
		public string TokenId { get; set; }

		// Token: 0x0600651C RID: 25884 RVA: 0x00020CE8 File Offset: 0x0001EEE8
		public bool IsDurationBased()
		{
			return false;
		}
	}
}
