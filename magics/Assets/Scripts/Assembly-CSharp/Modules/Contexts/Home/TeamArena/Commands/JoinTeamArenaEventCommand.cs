using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.TeamArena.Commands
{
	// Token: 0x02000614 RID: 1556
	public class JoinTeamArenaEventCommand : ICommand
	{
		// Token: 0x06002EC4 RID: 11972 RVA: 0x0000F725 File Offset: 0x0000D925
		public JoinTeamArenaEventCommand(bool pressedContinue, bool swipeToTeams = true)
		{
		}

		// Token: 0x06002EC5 RID: 11973 RVA: 0x0000F72D File Offset: 0x0000D92D
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002EC6 RID: 11974 RVA: 0x0000F730 File Offset: 0x0000D930
		public void Dispose()
		{
		}

		// Token: 0x04001A7F RID: 6783
		private readonly TeamArenaService _teamArenaService;

		// Token: 0x04001A80 RID: 6784
		private readonly TeamsService _teamsService;

		// Token: 0x04001A81 RID: 6785
		private readonly bool _pressedContinue;

		// Token: 0x04001A82 RID: 6786
		private readonly bool _swipeToTeams;
	}
}
