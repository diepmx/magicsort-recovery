using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Teams.Scripts.UI.Commands
{
	// Token: 0x020005A1 RID: 1441
	public class UpdateMemberRoleCommand : TeamsCommandBase
	{
		// Token: 0x06002B61 RID: 11105 RVA: 0x0000E6A7 File Offset: 0x0000C8A7
		public UpdateMemberRoleCommand(TeamMemberViewModel userData, bool promote, int coleaderCountInTeam)
		{
		}

		// Token: 0x06002B62 RID: 11106 RVA: 0x0000E6AF File Offset: 0x0000C8AF
		public override Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002B63 RID: 11107 RVA: 0x0000E6B2 File Offset: 0x0000C8B2
		public override void Dispose()
		{
		}

		// Token: 0x040017CD RID: 6093
		private bool _promote;

		// Token: 0x040017CE RID: 6094
		private TeamMemberViewModel _userData;

		// Token: 0x040017CF RID: 6095
		private TeamsService _teamsService;

		// Token: 0x040017D0 RID: 6096
		private IPopUpService _popUpService;

		// Token: 0x040017D1 RID: 6097
		private int _coleaderCountInTeam;
	}
}
