using System;

namespace Modules.Contexts.Home.MagicLab.Scripts
{
	// Token: 0x02000919 RID: 2329
	[Serializable]
	public class MagicLabModel
	{
		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x06004D7C RID: 19836 RVA: 0x000194DB File Offset: 0x000176DB
		// (set) Token: 0x06004D7D RID: 19837 RVA: 0x000194E3 File Offset: 0x000176E3
		public bool IsEventIntroducedEverInLifeTime { get; set; }

		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x06004D7E RID: 19838 RVA: 0x000194EC File Offset: 0x000176EC
		// (set) Token: 0x06004D7F RID: 19839 RVA: 0x000194F4 File Offset: 0x000176F4
		public MagicLabCacheModel CacheModel { get; set; }
	}
}
