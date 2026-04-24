using System;

namespace Modules.Contexts.Home.JetpackRace.Scripts
{
	// Token: 0x020009A9 RID: 2473
	[Serializable]
	public class JetpackRaceModel
	{
		// Token: 0x17000F87 RID: 3975
		// (get) Token: 0x06005337 RID: 21303 RVA: 0x0001B2C0 File Offset: 0x000194C0
		// (set) Token: 0x06005338 RID: 21304 RVA: 0x0001B2C8 File Offset: 0x000194C8
		public int WinRecord { get; set; }

		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x06005339 RID: 21305 RVA: 0x0001B2D1 File Offset: 0x000194D1
		// (set) Token: 0x0600533A RID: 21306 RVA: 0x0001B2D9 File Offset: 0x000194D9
		public JetPackRaceCacheModel JetPackRaceCache { get; set; }

		// Token: 0x17000F89 RID: 3977
		// (get) Token: 0x0600533B RID: 21307 RVA: 0x0001B2E2 File Offset: 0x000194E2
		// (set) Token: 0x0600533C RID: 21308 RVA: 0x0001B2EA File Offset: 0x000194EA
		public bool HasUsedLimitlessLife { get; set; }

		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x0600533D RID: 21309 RVA: 0x0001B2F3 File Offset: 0x000194F3
		// (set) Token: 0x0600533E RID: 21310 RVA: 0x0001B2FB File Offset: 0x000194FB
		public bool IsEventIntroducedEverInLifeTime { get; set; }

		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x0600533F RID: 21311 RVA: 0x0001B304 File Offset: 0x00019504
		// (set) Token: 0x06005340 RID: 21312 RVA: 0x0001B30C File Offset: 0x0001950C
		public bool IsJoinPopupIntroduced { get; set; }
	}
}
