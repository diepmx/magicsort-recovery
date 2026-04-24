using System;
using System.Collections.Generic;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.TeamArena.UI.Popups
{
	// Token: 0x020005F9 RID: 1529
	public class TeamArenaEventPopupArgs : PopUpArguments
	{
		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06002E13 RID: 11795 RVA: 0x0000F4D9 File Offset: 0x0000D6D9
		public bool ShowClaim
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040019D7 RID: 6615
		public List<TeamArenaProgressStepViewModel> Steps;

		// Token: 0x040019D8 RID: 6616
		public bool StepsCompleted;

		// Token: 0x040019D9 RID: 6617
		public TeamArenaEventResultViewModel EventResult;

		// Token: 0x040019DA RID: 6618
		public bool CanContributeEvent;

		// Token: 0x040019DB RID: 6619
		public bool ShowForceInfo;
	}
}
