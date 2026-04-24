using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000538 RID: 1336
	public class TeamDetailsViewModel
	{
		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x0600281C RID: 10268 RVA: 0x0000DA0B File Offset: 0x0000BC0B
		// (set) Token: 0x0600281D RID: 10269 RVA: 0x0000DA13 File Offset: 0x0000BC13
		public TeamViewModel Team { get; set; }

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x0600281E RID: 10270 RVA: 0x0000DA1C File Offset: 0x0000BC1C
		// (set) Token: 0x0600281F RID: 10271 RVA: 0x0000DA24 File Offset: 0x0000BC24
		public List<TeamMemberViewModel> Members { get; set; }

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06002820 RID: 10272 RVA: 0x0000DA2D File Offset: 0x0000BC2D
		// (set) Token: 0x06002821 RID: 10273 RVA: 0x0000DA35 File Offset: 0x0000BC35
		public int ErrorCode { get; set; }
	}
}
