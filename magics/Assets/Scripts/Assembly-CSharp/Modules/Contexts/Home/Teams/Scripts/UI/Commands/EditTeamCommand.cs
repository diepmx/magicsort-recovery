using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Teams.Scripts.UI.Commands
{
	// Token: 0x02000598 RID: 1432
	public class EditTeamCommand : TeamsCommandBase
	{
		// Token: 0x06002B35 RID: 11061 RVA: 0x0000E600 File Offset: 0x0000C800
		public EditTeamCommand(EditTeamRequestModel request)
		{
		}

		// Token: 0x06002B36 RID: 11062 RVA: 0x0000E608 File Offset: 0x0000C808
		public override Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002B37 RID: 11063 RVA: 0x0000E60B File Offset: 0x0000C80B
		public override void Dispose()
		{
		}

		// Token: 0x040017B5 RID: 6069
		private readonly EditTeamRequestModel _request;

		// Token: 0x040017B6 RID: 6070
		private readonly TeamsService _teamsService;

		// Token: 0x040017B7 RID: 6071
		private readonly IPopUpService _popUpService;
	}
}
