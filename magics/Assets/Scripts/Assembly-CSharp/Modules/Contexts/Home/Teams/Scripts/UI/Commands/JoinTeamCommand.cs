using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Teams.Scripts.UI.Commands
{
	// Token: 0x02000599 RID: 1433
	public class JoinTeamCommand : TeamsCommandBase
	{
		// Token: 0x06002B38 RID: 11064 RVA: 0x0000E60D File Offset: 0x0000C80D
		public JoinTeamCommand(TeamViewModel teamData)
		{
		}

		// Token: 0x06002B39 RID: 11065 RVA: 0x0000E615 File Offset: 0x0000C815
		public override Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002B3A RID: 11066 RVA: 0x0000E618 File Offset: 0x0000C818
		public override void Dispose()
		{
		}

		// Token: 0x06002B3B RID: 11067 RVA: 0x0000E61A File Offset: 0x0000C81A
		private Task ProcessErrorCodeInternal(int errorCode)
		{
			return null;
		}

		// Token: 0x06002B3C RID: 11068 RVA: 0x0000E61D File Offset: 0x0000C81D
		private Task<bool> ChangeTeam()
		{
			return null;
		}

		// Token: 0x040017B8 RID: 6072
		private TeamViewModel _teamModel;

		// Token: 0x040017B9 RID: 6073
		private readonly TeamsService _teamsService;

		// Token: 0x040017BA RID: 6074
		private readonly IPopUpService _popUpService;

		// Token: 0x040017BB RID: 6075
		private readonly IPlayerService _playerService;
	}
}
