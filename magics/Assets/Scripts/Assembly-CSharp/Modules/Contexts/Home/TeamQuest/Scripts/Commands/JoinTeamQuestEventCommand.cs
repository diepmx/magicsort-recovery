using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.TeamQuest.Scripts.Commands
{
	// Token: 0x020005D3 RID: 1491
	public class JoinTeamQuestEventCommand : ICommand
	{
		// Token: 0x06002D12 RID: 11538 RVA: 0x0000EF99 File Offset: 0x0000D199
		public JoinTeamQuestEventCommand(bool showLeaderboard, bool swipeToTeams = true)
		{
		}

		// Token: 0x06002D13 RID: 11539 RVA: 0x0000EFA1 File Offset: 0x0000D1A1
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002D14 RID: 11540 RVA: 0x0000EFA4 File Offset: 0x0000D1A4
		public void Dispose()
		{
		}

		// Token: 0x04001908 RID: 6408
		private readonly TeamQuestService _teamQuestService;

		// Token: 0x04001909 RID: 6409
		private readonly TeamsService _teamsService;

		// Token: 0x0400190A RID: 6410
		private readonly bool _showLeaderboard;

		// Token: 0x0400190B RID: 6411
		private readonly bool _swipeToTeams;
	}
}
