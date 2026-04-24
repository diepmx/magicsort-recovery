using System;

namespace Modules.Contexts.Home.DailyReward.Scripts
{
	// Token: 0x02000A4C RID: 2636
	[Serializable]
	public class DailyRewardProbabilityModel
	{
		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x06005966 RID: 22886 RVA: 0x0001D45D File Offset: 0x0001B65D
		// (set) Token: 0x06005967 RID: 22887 RVA: 0x0001D465 File Offset: 0x0001B665
		public int Undo { get; set; }

		// Token: 0x170010E7 RID: 4327
		// (get) Token: 0x06005968 RID: 22888 RVA: 0x0001D46E File Offset: 0x0001B66E
		// (set) Token: 0x06005969 RID: 22889 RVA: 0x0001D476 File Offset: 0x0001B676
		public int Shuffle { get; set; }

		// Token: 0x170010E8 RID: 4328
		// (get) Token: 0x0600596A RID: 22890 RVA: 0x0001D47F File Offset: 0x0001B67F
		// (set) Token: 0x0600596B RID: 22891 RVA: 0x0001D487 File Offset: 0x0001B687
		public int ExtraBottle { get; set; }

		// Token: 0x170010E9 RID: 4329
		// (get) Token: 0x0600596C RID: 22892 RVA: 0x0001D490 File Offset: 0x0001B690
		// (set) Token: 0x0600596D RID: 22893 RVA: 0x0001D498 File Offset: 0x0001B698
		public int Coin { get; set; }

		// Token: 0x170010EA RID: 4330
		// (get) Token: 0x0600596E RID: 22894 RVA: 0x0001D4A1 File Offset: 0x0001B6A1
		// (set) Token: 0x0600596F RID: 22895 RVA: 0x0001D4A9 File Offset: 0x0001B6A9
		public int Life { get; set; }

		// Token: 0x170010EB RID: 4331
		// (get) Token: 0x06005970 RID: 22896 RVA: 0x0001D4B2 File Offset: 0x0001B6B2
		// (set) Token: 0x06005971 RID: 22897 RVA: 0x0001D4BA File Offset: 0x0001B6BA
		public DailyRewardCoinProbabilityModel CoinProbabilities { get; set; }

		// Token: 0x170010EC RID: 4332
		// (get) Token: 0x06005972 RID: 22898 RVA: 0x0001D4C3 File Offset: 0x0001B6C3
		// (set) Token: 0x06005973 RID: 22899 RVA: 0x0001D4CB File Offset: 0x0001B6CB
		public DailyRewardUnlimitedLifeProbabilityModel UnlimitedLifeProbabilities { get; set; }
	}
}
