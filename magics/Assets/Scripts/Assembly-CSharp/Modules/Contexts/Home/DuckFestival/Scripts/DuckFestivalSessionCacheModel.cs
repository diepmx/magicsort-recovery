using System;
using System.Collections.Generic;
using Modules.Contexts.Home.DuckFestival.Scripts.UI;

namespace Modules.Contexts.Home.DuckFestival.Scripts
{
	// Token: 0x02000A14 RID: 2580
	public class DuckFestivalSessionCacheModel
	{
		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x06005715 RID: 22293 RVA: 0x0001C844 File Offset: 0x0001AA44
		// (set) Token: 0x06005716 RID: 22294 RVA: 0x0001C84C File Offset: 0x0001AA4C
		public List<DuckFestivalProgressModel> ProgressModel { get; set; }

		// Token: 0x1700106F RID: 4207
		// (get) Token: 0x06005717 RID: 22295 RVA: 0x0001C855 File Offset: 0x0001AA55
		// (set) Token: 0x06005718 RID: 22296 RVA: 0x0001C85D File Offset: 0x0001AA5D
		public int ExtraEarnedProgress { get; set; }

		// Token: 0x040031DD RID: 12765
		public bool IsLeaderboardSorted;
	}
}
