using System;

namespace Modules.Contexts.Home.WheelOfFortune
{
	// Token: 0x02000499 RID: 1177
	[Serializable]
	public class WheelOfFortuneDataModel
	{
		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x060020A2 RID: 8354 RVA: 0x0000B1C8 File Offset: 0x000093C8
		// (set) Token: 0x060020A3 RID: 8355 RVA: 0x0000B1D0 File Offset: 0x000093D0
		public bool IsEventIntroducedEverInLifeTime { get; set; }

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x060020A4 RID: 8356 RVA: 0x0000B1D9 File Offset: 0x000093D9
		// (set) Token: 0x060020A5 RID: 8357 RVA: 0x0000B1E1 File Offset: 0x000093E1
		public int CachedConfigType { get; set; }

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x060020A6 RID: 8358 RVA: 0x0000B1EA File Offset: 0x000093EA
		// (set) Token: 0x060020A7 RID: 8359 RVA: 0x0000B1F2 File Offset: 0x000093F2
		public WheelOfFortuneCacheModel CacheModel { get; set; }
	}
}
