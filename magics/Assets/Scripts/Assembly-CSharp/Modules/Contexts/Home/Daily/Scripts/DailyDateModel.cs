using System;

namespace Modules.Contexts.Home.Daily.Scripts
{
	// Token: 0x02000B20 RID: 2848
	[Serializable]
	public struct DailyDateModel
	{
		// Token: 0x1700129B RID: 4763
		// (get) Token: 0x06006233 RID: 25139 RVA: 0x00020098 File Offset: 0x0001E298
		// (set) Token: 0x06006234 RID: 25140 RVA: 0x000200A0 File Offset: 0x0001E2A0
		public DailyDateState DailyDateState { readonly get; set; }

		// Token: 0x1700129C RID: 4764
		// (get) Token: 0x06006235 RID: 25141 RVA: 0x000200A9 File Offset: 0x0001E2A9
		// (set) Token: 0x06006236 RID: 25142 RVA: 0x000200B1 File Offset: 0x0001E2B1
		public DateTime DateTime { readonly get; set; }
	}
}
