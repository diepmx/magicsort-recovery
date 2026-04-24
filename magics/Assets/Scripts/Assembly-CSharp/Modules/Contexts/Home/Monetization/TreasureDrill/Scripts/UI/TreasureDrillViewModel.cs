using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI
{
	// Token: 0x020007AF RID: 1967
	public class TreasureDrillViewModel
	{
		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x06003E9C RID: 16028 RVA: 0x0001494B File Offset: 0x00012B4B
		// (set) Token: 0x06003E9D RID: 16029 RVA: 0x00014953 File Offset: 0x00012B53
		public DateTime EndDate { get; set; }

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x06003E9E RID: 16030 RVA: 0x0001495C File Offset: 0x00012B5C
		// (set) Token: 0x06003E9F RID: 16031 RVA: 0x00014964 File Offset: 0x00012B64
		public IAPConfigModel IAPConfigModel { get; set; }

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06003EA0 RID: 16032 RVA: 0x0001496D File Offset: 0x00012B6D
		// (set) Token: 0x06003EA1 RID: 16033 RVA: 0x00014975 File Offset: 0x00012B75
		public List<TreasureDrillStepViewModel> StepViewModels { get; set; }

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x06003EA2 RID: 16034 RVA: 0x0001497E File Offset: 0x00012B7E
		// (set) Token: 0x06003EA3 RID: 16035 RVA: 0x00014986 File Offset: 0x00012B86
		public bool IsPurchased { get; set; }

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x06003EA4 RID: 16036 RVA: 0x0001498F File Offset: 0x00012B8F
		// (set) Token: 0x06003EA5 RID: 16037 RVA: 0x00014997 File Offset: 0x00012B97
		public int CurrentStep { get; set; }

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06003EA6 RID: 16038 RVA: 0x000149A0 File Offset: 0x00012BA0
		// (set) Token: 0x06003EA7 RID: 16039 RVA: 0x000149A8 File Offset: 0x00012BA8
		public int TargetStep { get; set; }

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06003EA8 RID: 16040 RVA: 0x000149B1 File Offset: 0x00012BB1
		// (set) Token: 0x06003EA9 RID: 16041 RVA: 0x000149B9 File Offset: 0x00012BB9
		public int Progress { get; set; }

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06003EAA RID: 16042 RVA: 0x000149C2 File Offset: 0x00012BC2
		// (set) Token: 0x06003EAB RID: 16043 RVA: 0x000149CA File Offset: 0x00012BCA
		public int LastSeenProgress { get; set; }

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06003EAC RID: 16044 RVA: 0x000149D3 File Offset: 0x00012BD3
		// (set) Token: 0x06003EAD RID: 16045 RVA: 0x000149DB File Offset: 0x00012BDB
		public bool HasUnseenProgress { get; set; }

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x06003EAE RID: 16046 RVA: 0x000149E4 File Offset: 0x00012BE4
		// (set) Token: 0x06003EAF RID: 16047 RVA: 0x000149EC File Offset: 0x00012BEC
		public bool HasUnseenCompletedStep { get; set; }

		// Token: 0x06003EB0 RID: 16048 RVA: 0x000149F5 File Offset: 0x00012BF5
		public int GetStepDifference()
		{
			return 0;
		}
	}
}
