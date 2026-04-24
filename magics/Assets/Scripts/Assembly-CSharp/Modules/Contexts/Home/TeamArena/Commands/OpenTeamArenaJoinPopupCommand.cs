using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.TeamArena.Commands
{
	// Token: 0x02000615 RID: 1557
	public class OpenTeamArenaJoinPopupCommand : ICommand
	{
		// Token: 0x06002EC7 RID: 11975 RVA: 0x0000F732 File Offset: 0x0000D932
		public OpenTeamArenaJoinPopupCommand(bool forced)
		{
		}

		// Token: 0x06002EC8 RID: 11976 RVA: 0x0000F73A File Offset: 0x0000D93A
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002EC9 RID: 11977 RVA: 0x0000F73D File Offset: 0x0000D93D
		public void Dispose()
		{
		}

		// Token: 0x04001A83 RID: 6787
		private readonly TeamArenaService _teamArenaService;

		// Token: 0x04001A84 RID: 6788
		private readonly TeamsService _teamsService;

		// Token: 0x04001A85 RID: 6789
		private readonly IPopUpService _popUpService;

		// Token: 0x04001A86 RID: 6790
		private readonly bool _forced;
	}
}
