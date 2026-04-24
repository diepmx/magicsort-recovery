using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.Daily.Scripts
{
	// Token: 0x02000B1D RID: 2845
	[Serializable]
	public class DailyModel
	{
		// Token: 0x17001295 RID: 4757
		// (get) Token: 0x06006209 RID: 25097 RVA: 0x0001FFDC File Offset: 0x0001E1DC
		// (set) Token: 0x0600620A RID: 25098 RVA: 0x0001FFE4 File Offset: 0x0001E1E4
		public List<DailyMonthModel> DailyMonthModels { get; set; }

		// Token: 0x17001296 RID: 4758
		// (get) Token: 0x0600620B RID: 25099 RVA: 0x0001FFED File Offset: 0x0001E1ED
		// (set) Token: 0x0600620C RID: 25100 RVA: 0x0001FFF5 File Offset: 0x0001E1F5
		public bool DailyIntroduced { get; set; }

		// Token: 0x17001297 RID: 4759
		// (get) Token: 0x0600620D RID: 25101 RVA: 0x0001FFFE File Offset: 0x0001E1FE
		// (set) Token: 0x0600620E RID: 25102 RVA: 0x00020006 File Offset: 0x0001E206
		public bool DidTutorialLevelPlay { get; set; }
	}
}
