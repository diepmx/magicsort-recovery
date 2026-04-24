using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts
{
	// Token: 0x020004F0 RID: 1264
	[Serializable]
	public class TowerWinStreakConfigModel
	{
		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06002519 RID: 9497 RVA: 0x0000C996 File Offset: 0x0000AB96
		// (set) Token: 0x0600251A RID: 9498 RVA: 0x0000C99E File Offset: 0x0000AB9E
		public bool IsEnabled { get; set; }

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x0600251B RID: 9499 RVA: 0x0000C9A7 File Offset: 0x0000ABA7
		// (set) Token: 0x0600251C RID: 9500 RVA: 0x0000C9AF File Offset: 0x0000ABAF
		public int EventType { get; set; }

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x0600251D RID: 9501 RVA: 0x0000C9B8 File Offset: 0x0000ABB8
		// (set) Token: 0x0600251E RID: 9502 RVA: 0x0000C9C0 File Offset: 0x0000ABC0
		public bool ShouldShowInLevelIcon { get; set; }

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x0600251F RID: 9503 RVA: 0x0000C9C9 File Offset: 0x0000ABC9
		// (set) Token: 0x06002520 RID: 9504 RVA: 0x0000C9D1 File Offset: 0x0000ABD1
		public int FirstLevelToShow { get; set; }

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06002521 RID: 9505 RVA: 0x0000C9DA File Offset: 0x0000ABDA
		// (set) Token: 0x06002522 RID: 9506 RVA: 0x0000C9E2 File Offset: 0x0000ABE2
		public List<TowerWinStreakStepConfigModel> Steps { get; set; }
	}
}
