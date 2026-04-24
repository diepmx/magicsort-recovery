using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using magicsort.schemas.v1.team;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Network.Socketv2;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000536 RID: 1334
	public class TeamsRemoteService : IService, IInitializable, IDisposable
	{
		// Token: 0x06002806 RID: 10246 RVA: 0x0000D9C6 File Offset: 0x0000BBC6
		public TeamsRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06002807 RID: 10247 RVA: 0x0000D9CE File Offset: 0x0000BBCE
		public void Initialize()
		{
		}

		// Token: 0x06002808 RID: 10248 RVA: 0x0000D9D0 File Offset: 0x0000BBD0
		public void Dispose()
		{
		}

		// Token: 0x06002809 RID: 10249 RVA: 0x0000D9D2 File Offset: 0x0000BBD2
		public Task<GetMyTeamResponse?> GetUserTeamSummary()
		{
			return null;
		}

		// Token: 0x0600280A RID: 10250 RVA: 0x0000D9D5 File Offset: 0x0000BBD5
		public Task<GetTeamWithMembersResponse?> GetTeamDetails(string teamId)
		{
			return null;
		}

		// Token: 0x0600280B RID: 10251 RVA: 0x0000D9D8 File Offset: 0x0000BBD8
		public Task<GetTeamWithMembersResponse?> CreateTeam(TeamCreateRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x0600280C RID: 10252 RVA: 0x0000D9DB File Offset: 0x0000BBDB
		public Task<GetTeamWithMembersResponse?> JoinTeam(TeamJoinRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x0600280D RID: 10253 RVA: 0x0000D9DE File Offset: 0x0000BBDE
		public Task<GetTeamWithMembersResponse?> ChangeTeam(ChangeTeamRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x0600280E RID: 10254 RVA: 0x0000D9E1 File Offset: 0x0000BBE1
		public Task<GetTeamsResponse?> SearchTeams(string keyword)
		{
			return null;
		}

		// Token: 0x0600280F RID: 10255 RVA: 0x0000D9E4 File Offset: 0x0000BBE4
		public Task<GetTeamsResponse?> GetTeamSuggestions()
		{
			return null;
		}

		// Token: 0x06002810 RID: 10256 RVA: 0x0000D9E7 File Offset: 0x0000BBE7
		public Task<GetTeamLeaderboardResponse?> GetTeamLeaderboard()
		{
			return null;
		}

		// Token: 0x06002811 RID: 10257 RVA: 0x0000D9EA File Offset: 0x0000BBEA
		public Task<TeamsWebResponse> EditTeam(EditTeamRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06002812 RID: 10258 RVA: 0x0000D9ED File Offset: 0x0000BBED
		public Task<TeamGetJoinRequestsResponse> GetJoinRequests(TeamsGetJoinRequestModel request)
		{
			return null;
		}

		// Token: 0x06002813 RID: 10259 RVA: 0x0000D9F0 File Offset: 0x0000BBF0
		public Task<TeamsWebResponse> ReplyJoinRequest(TeamReplyJoinRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06002814 RID: 10260 RVA: 0x0000D9F3 File Offset: 0x0000BBF3
		public Task<TeamsWebResponse> KickMember(TeamKickMemberRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06002815 RID: 10261 RVA: 0x0000D9F6 File Offset: 0x0000BBF6
		public Task<TeamsWebResponse> SendJoinTeamRequest(TeamJoinRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06002816 RID: 10262 RVA: 0x0000D9F9 File Offset: 0x0000BBF9
		public Task<TeamsWebResponse> LeaveTeam(TeamLeaveRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06002817 RID: 10263 RVA: 0x0000D9FC File Offset: 0x0000BBFC
		public Task<TeamsWebResponse> UpdateMemberRole(TeamUpdateMemberRoleRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06002818 RID: 10264 RVA: 0x0000D9FF File Offset: 0x0000BBFF
		public Task<GetHelpsResponse> GetUserFreeLives()
		{
			return null;
		}

		// Token: 0x06002819 RID: 10265 RVA: 0x0000DA02 File Offset: 0x0000BC02
		public Task<TeamsWebResponse> ClaimHelps(ClaimHelpRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x0600281A RID: 10266 RVA: 0x0000DA05 File Offset: 0x0000BC05
		public Task<List<SocketMessage<TeamChatMessage>>> FetchChatHistory(TeamChatHistoryRequestModel request)
		{
			return null;
		}

		// Token: 0x0600281B RID: 10267 RVA: 0x0000DA08 File Offset: 0x0000BC08
		private bool IsResponseValid<T>(ApiResponse<T> response) where T : TeamsWebResponse
		{
			return false;
		}

		// Token: 0x04001575 RID: 5493
		private HttpProxy _httpProxy;

		// Token: 0x04001576 RID: 5494
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04001577 RID: 5495
		private CancellationTokenSource _cts;
	}
}
