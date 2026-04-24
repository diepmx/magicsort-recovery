using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Home.MagicStreakTournament.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Teams.Scripts.UI.Commands
{
	// Token: 0x0200059E RID: 1438
	public class ShowTeamCommand : TeamsCommandBase
	{
		// Token: 0x06002B4B RID: 11083 RVA: 0x0000E659 File Offset: 0x0000C859
		public ShowTeamCommand(string id, bool closePreviousPopup = false)
		{
		}

		// Token: 0x06002B4C RID: 11084 RVA: 0x0000E661 File Offset: 0x0000C861
		public override Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002B4D RID: 11085 RVA: 0x0000E664 File Offset: 0x0000C864
		private void CloseTeamInfoPopupIfOpened()
		{
		}

		// Token: 0x06002B4E RID: 11086 RVA: 0x0000E666 File Offset: 0x0000C866
		private Task ClosePreviousPopup()
		{
			return null;
		}

		// Token: 0x06002B4F RID: 11087 RVA: 0x0000E669 File Offset: 0x0000C869
		public override void Dispose()
		{
		}

		// Token: 0x06002B50 RID: 11088 RVA: 0x0000E66B File Offset: 0x0000C86B
		private void RequestProfileImages(List<TeamJoinRequestInfo> requests, List<TeamMemberViewModel> users)
		{
		}

		// Token: 0x06002B51 RID: 11089 RVA: 0x0000E66D File Offset: 0x0000C86D
		private void UpdateUsersTeamMemberCount(TeamDetailsViewModel teamData)
		{
		}

		// Token: 0x040017C7 RID: 6087
		private string _teamId;

		// Token: 0x040017C8 RID: 6088
		private TeamsService _teamsService;

		// Token: 0x040017C9 RID: 6089
		private IPopUpService _popUpService;

		// Token: 0x040017CA RID: 6090
		private ProfileSpriteCacheService _cacheService;

		// Token: 0x040017CB RID: 6091
		private bool _closePreviousPopup;
	}
}
