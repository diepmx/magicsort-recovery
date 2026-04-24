using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000571 RID: 1393
	public class TeamChangePopupArguments : PopUpArguments
	{
		// Token: 0x040016BC RID: 5820
		public TaskCompletionSource<bool> TeamChangeTcs;

		// Token: 0x040016BD RID: 5821
		public TeamViewModel CandidateTeam;
	}
}
