using System;

namespace Modules.Contexts.Home.WheelOfFortune
{
	// Token: 0x02000497 RID: 1175
	[Serializable]
	public class WheelOfFortuneRewardProbability
	{
		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06002095 RID: 8341 RVA: 0x0000B15A File Offset: 0x0000935A
		// (set) Token: 0x06002096 RID: 8342 RVA: 0x0000B162 File Offset: 0x00009362
		public int StageId { get; set; }

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06002097 RID: 8343 RVA: 0x0000B16B File Offset: 0x0000936B
		// (set) Token: 0x06002098 RID: 8344 RVA: 0x0000B173 File Offset: 0x00009373
		public float Premium { get; set; }

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06002099 RID: 8345 RVA: 0x0000B17C File Offset: 0x0000937C
		// (set) Token: 0x0600209A RID: 8346 RVA: 0x0000B184 File Offset: 0x00009384
		public float Basic { get; set; }

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x0600209B RID: 8347 RVA: 0x0000B18D File Offset: 0x0000938D
		// (set) Token: 0x0600209C RID: 8348 RVA: 0x0000B195 File Offset: 0x00009395
		public float Poor { get; set; }

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x0600209D RID: 8349 RVA: 0x0000B19E File Offset: 0x0000939E
		// (set) Token: 0x0600209E RID: 8350 RVA: 0x0000B1A6 File Offset: 0x000093A6
		public float Premium1 { get; set; }

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x0600209F RID: 8351 RVA: 0x0000B1AF File Offset: 0x000093AF
		// (set) Token: 0x060020A0 RID: 8352 RVA: 0x0000B1B7 File Offset: 0x000093B7
		public float Premium2 { get; set; }
	}
}
