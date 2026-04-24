using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200054F RID: 1359
	public class BadgeContainerViewModel
	{
		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06002910 RID: 10512 RVA: 0x0000DE84 File Offset: 0x0000C084
		// (set) Token: 0x06002911 RID: 10513 RVA: 0x0000DE8C File Offset: 0x0000C08C
		public List<int> BadgeIds { get; set; }

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06002912 RID: 10514 RVA: 0x0000DE95 File Offset: 0x0000C095
		// (set) Token: 0x06002913 RID: 10515 RVA: 0x0000DE9D File Offset: 0x0000C09D
		public int SelectedBadgeId { get; set; }
	}
}
