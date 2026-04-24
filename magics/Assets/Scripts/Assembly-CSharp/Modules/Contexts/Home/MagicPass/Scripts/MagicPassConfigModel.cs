using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;

namespace Modules.Contexts.Home.MagicPass.Scripts
{
	// Token: 0x020008E5 RID: 2277
	[Serializable]
	public class MagicPassConfigModel
	{
		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x06004AE9 RID: 19177 RVA: 0x00018841 File Offset: 0x00016A41
		// (set) Token: 0x06004AEA RID: 19178 RVA: 0x00018849 File Offset: 0x00016A49
		public bool IsEnabled { get; set; }

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x06004AEB RID: 19179 RVA: 0x00018852 File Offset: 0x00016A52
		// (set) Token: 0x06004AEC RID: 19180 RVA: 0x0001885A File Offset: 0x00016A5A
		public int EventType { get; set; }

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x06004AED RID: 19181 RVA: 0x00018863 File Offset: 0x00016A63
		// (set) Token: 0x06004AEE RID: 19182 RVA: 0x0001886B File Offset: 0x00016A6B
		public int FirstLevelToShow { get; set; }

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x06004AEF RID: 19183 RVA: 0x00018874 File Offset: 0x00016A74
		// (set) Token: 0x06004AF0 RID: 19184 RVA: 0x0001887C File Offset: 0x00016A7C
		public int NormalLevelKeyCount { get; set; }

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x06004AF1 RID: 19185 RVA: 0x00018885 File Offset: 0x00016A85
		// (set) Token: 0x06004AF2 RID: 19186 RVA: 0x0001888D File Offset: 0x00016A8D
		public int HardLevelKeyCount { get; set; }

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x06004AF3 RID: 19187 RVA: 0x00018896 File Offset: 0x00016A96
		// (set) Token: 0x06004AF4 RID: 19188 RVA: 0x0001889E File Offset: 0x00016A9E
		public int SuperHardLevelKeyCount { get; set; }

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x06004AF5 RID: 19189 RVA: 0x000188A7 File Offset: 0x00016AA7
		// (set) Token: 0x06004AF6 RID: 19190 RVA: 0x000188AF File Offset: 0x00016AAF
		public int TicketClaimReward { get; set; }

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x06004AF7 RID: 19191 RVA: 0x000188B8 File Offset: 0x00016AB8
		// (set) Token: 0x06004AF8 RID: 19192 RVA: 0x000188C0 File Offset: 0x00016AC0
		public List<MagicPassStepModel> Steps { get; set; }

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x06004AF9 RID: 19193 RVA: 0x000188C9 File Offset: 0x00016AC9
		// (set) Token: 0x06004AFA RID: 19194 RVA: 0x000188D1 File Offset: 0x00016AD1
		public int VaultStepCount { get; set; }

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x06004AFB RID: 19195 RVA: 0x000188DA File Offset: 0x00016ADA
		// (set) Token: 0x06004AFC RID: 19196 RVA: 0x000188E2 File Offset: 0x00016AE2
		public int VaultStepKeyCount { get; set; }

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x06004AFD RID: 19197 RVA: 0x000188EB File Offset: 0x00016AEB
		// (set) Token: 0x06004AFE RID: 19198 RVA: 0x000188F3 File Offset: 0x00016AF3
		public int VaultStepCoinAmount { get; set; }

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x06004AFF RID: 19199 RVA: 0x000188FC File Offset: 0x00016AFC
		// (set) Token: 0x06004B00 RID: 19200 RVA: 0x00018904 File Offset: 0x00016B04
		public IAPConfigModel IAPConfigModel { get; set; }

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x06004B01 RID: 19201 RVA: 0x0001890D File Offset: 0x00016B0D
		// (set) Token: 0x06004B02 RID: 19202 RVA: 0x00018915 File Offset: 0x00016B15
		public Dictionary<string, IAPConfigModel> IAPConfigModelsSegmented { get; set; }
	}
}
