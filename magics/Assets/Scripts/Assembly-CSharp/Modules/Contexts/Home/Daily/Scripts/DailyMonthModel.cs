using System;

namespace Modules.Contexts.Home.Daily.Scripts
{
	// Token: 0x02000B1E RID: 2846
	[Serializable]
	public class DailyMonthModel
	{
		// Token: 0x17001298 RID: 4760
		// (get) Token: 0x06006210 RID: 25104 RVA: 0x00020017 File Offset: 0x0001E217
		// (set) Token: 0x06006211 RID: 25105 RVA: 0x0002001F File Offset: 0x0001E21F
		public DateTime Date { get; set; }

		// Token: 0x17001299 RID: 4761
		// (get) Token: 0x06006212 RID: 25106 RVA: 0x00020028 File Offset: 0x0001E228
		// (set) Token: 0x06006213 RID: 25107 RVA: 0x00020030 File Offset: 0x0001E230
		public int ClaimedDays { get; set; }

		// Token: 0x1700129A RID: 4762
		// (get) Token: 0x06006214 RID: 25108 RVA: 0x00020039 File Offset: 0x0001E239
		// (set) Token: 0x06006215 RID: 25109 RVA: 0x00020041 File Offset: 0x0001E241
		public int UnlockedDays { get; set; }
	}
}
