using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Teams.Scripts.UI.Commands
{
	// Token: 0x0200059A RID: 1434
	public class KickUserFromTeamCommand : TeamsCommandBase
	{
		// Token: 0x06002B3D RID: 11069 RVA: 0x0000E620 File Offset: 0x0000C820
		public KickUserFromTeamCommand(TeamMemberViewModel userToKick, string teamId)
		{
		}

		// Token: 0x06002B3E RID: 11070 RVA: 0x0000E628 File Offset: 0x0000C828
		public override Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002B3F RID: 11071 RVA: 0x0000E62B File Offset: 0x0000C82B
		public override void Dispose()
		{
		}

		// Token: 0x06002B40 RID: 11072 RVA: 0x0000E62D File Offset: 0x0000C82D
		private Task KickUser()
		{
			return null;
		}

		// Token: 0x040017BC RID: 6076
		private TeamMemberViewModel _userToKick;

		// Token: 0x040017BD RID: 6077
		private string _teamId;

		// Token: 0x040017BE RID: 6078
		private TeamsService _teamsService;

		// Token: 0x040017BF RID: 6079
		private IPopUpService _popUpService;
	}
}
