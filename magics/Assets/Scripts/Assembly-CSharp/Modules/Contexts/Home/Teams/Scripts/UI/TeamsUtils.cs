using System;
using System.Collections.Generic;
using magicsort.schemas.v1.common;
using magicsort.schemas.v1.team;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000545 RID: 1349
	public static class TeamsUtils
	{
		// Token: 0x060028C1 RID: 10433 RVA: 0x0000DD8C File Offset: 0x0000BF8C
		public static TeamViewModel GetTeamViewModel(TeamSummary? summary)
		{
			return null;
		}

		// Token: 0x060028C2 RID: 10434 RVA: 0x0000DD8F File Offset: 0x0000BF8F
		public static TeamDetailsViewModel GetTeamDetailsViewModel(GetTeamWithMembersResponse response)
		{
			return null;
		}

		// Token: 0x060028C3 RID: 10435 RVA: 0x0000DD92 File Offset: 0x0000BF92
		private static TeamViewModel GetTeamData(GetTeamWithMembersResponse response)
		{
			return null;
		}

		// Token: 0x060028C4 RID: 10436 RVA: 0x0000DD95 File Offset: 0x0000BF95
		private static List<TeamMemberViewModel> GetTeamMembers(GetTeamWithMembersResponse getTeamWithMembersResponse)
		{
			return null;
		}

		// Token: 0x060028C5 RID: 10437 RVA: 0x0000DD98 File Offset: 0x0000BF98
		public static List<TeamViewModel> GetTeams(GetTeamsResponse response)
		{
			return null;
		}

		// Token: 0x060028C6 RID: 10438 RVA: 0x0000DD9B File Offset: 0x0000BF9B
		public static TeamGetJoinRequestsResponse GetJoinRequests(GetTeamRequestsResponse response)
		{
			return null;
		}

		// Token: 0x060028C7 RID: 10439 RVA: 0x0000DD9E File Offset: 0x0000BF9E
		private static TeamJoinRequestInfo GetJoinRequest(TeamRequest requestFb)
		{
			return null;
		}

		// Token: 0x060028C8 RID: 10440 RVA: 0x0000DDA1 File Offset: 0x0000BFA1
		public static int GetErrorCode(BaseResponse? response)
		{
			return 0;
		}

		// Token: 0x060028C9 RID: 10441 RVA: 0x0000DDA4 File Offset: 0x0000BFA4
		public static void UpdateLeaderboardTeam(TeamLeaderboardSummary countryTeamLeaderboard, LeaderboardTeam leaderboardTeam)
		{
		}

		// Token: 0x060028CA RID: 10442 RVA: 0x0000DDA6 File Offset: 0x0000BFA6
		public static TeamHelpData GetTeamHelp(TeamHelp help)
		{
			return null;
		}
	}
}
