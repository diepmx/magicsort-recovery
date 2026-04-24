using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200057A RID: 1402
	public class TeamKickPopupArguments : PopUpArguments
	{
		// Token: 0x04001719 RID: 5913
		public TeamMemberViewModel UserSummary;

		// Token: 0x0400171A RID: 5914
		public TaskCompletionSource<bool> Tcs;
	}
}
