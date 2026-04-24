using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Teams.Scripts.UI.Commands
{
	// Token: 0x0200059C RID: 1436
	public class RefreshTeamInfoCommand : ICommand
	{
		// Token: 0x06002B45 RID: 11077 RVA: 0x0000E63F File Offset: 0x0000C83F
		public RefreshTeamInfoCommand(string teamId)
		{
		}

		// Token: 0x06002B46 RID: 11078 RVA: 0x0000E647 File Offset: 0x0000C847
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002B47 RID: 11079 RVA: 0x0000E64A File Offset: 0x0000C84A
		public void Dispose()
		{
		}

		// Token: 0x040017C0 RID: 6080
		private readonly string _teamId;

		// Token: 0x040017C1 RID: 6081
		private readonly TeamsService _teamsService;

		// Token: 0x040017C2 RID: 6082
		private readonly IPopUpService _popUpService;
	}
}
