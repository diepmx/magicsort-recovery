using System;

namespace Modules.Contexts.Home.WheelOfFortune
{
	// Token: 0x02000494 RID: 1172
	[Serializable]
	public class WheelOfFortuneConfigModel
	{
		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06002086 RID: 8326 RVA: 0x0000B0DC File Offset: 0x000092DC
		// (set) Token: 0x06002087 RID: 8327 RVA: 0x0000B0E4 File Offset: 0x000092E4
		public int FirstLevelToShow { get; set; }

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06002088 RID: 8328 RVA: 0x0000B0ED File Offset: 0x000092ED
		// (set) Token: 0x06002089 RID: 8329 RVA: 0x0000B0F5 File Offset: 0x000092F5
		public bool IsNotificationEnabled { get; set; }

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x0600208A RID: 8330 RVA: 0x0000B0FE File Offset: 0x000092FE
		// (set) Token: 0x0600208B RID: 8331 RVA: 0x0000B106 File Offset: 0x00009306
		public int MinBundleDownloadLevel { get; set; }

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x0600208C RID: 8332 RVA: 0x0000B10F File Offset: 0x0000930F
		// (set) Token: 0x0600208D RID: 8333 RVA: 0x0000B117 File Offset: 0x00009317
		public WheelOfFortuneRewardProbabilities RewardProbabilities { get; set; }
	}
}
