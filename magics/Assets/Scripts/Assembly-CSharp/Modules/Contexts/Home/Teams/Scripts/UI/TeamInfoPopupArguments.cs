using System;
using System.Collections.Generic;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000575 RID: 1397
	public class TeamInfoPopupArguments : PopUpArguments
	{
		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06002A2D RID: 10797 RVA: 0x0000E210 File Offset: 0x0000C410
		// (set) Token: 0x06002A2E RID: 10798 RVA: 0x0000E218 File Offset: 0x0000C418
		public TeamDetailsViewModel TeamDetails { get; set; }

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06002A2F RID: 10799 RVA: 0x0000E221 File Offset: 0x0000C421
		// (set) Token: 0x06002A30 RID: 10800 RVA: 0x0000E229 File Offset: 0x0000C429
		public List<TeamJoinRequestInfo> JoinRequests { get; set; }
	}
}
