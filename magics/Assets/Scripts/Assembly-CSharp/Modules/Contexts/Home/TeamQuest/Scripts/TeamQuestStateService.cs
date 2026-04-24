using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.TeamQuest.Scripts
{
	// Token: 0x020005B5 RID: 1461
	public class TeamQuestStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06002C20 RID: 11296 RVA: 0x0000EA7B File Offset: 0x0000CC7B
		public TeamQuestStateService(TeamQuestService teamQuestService, TeamQuestDataService teamQuestDataService, IPlayerService playerService)
		{
		}

		// Token: 0x06002C21 RID: 11297 RVA: 0x0000EA83 File Offset: 0x0000CC83
		public void Initialize()
		{
		}

		// Token: 0x06002C22 RID: 11298 RVA: 0x0000EA85 File Offset: 0x0000CC85
		public void Dispose()
		{
		}

		// Token: 0x06002C23 RID: 11299 RVA: 0x0002955C File Offset: 0x0002775C
		private TeamQuestStateType GetEventState()
		{
			return TeamQuestStateType.Disable;
		}

		// Token: 0x06002C24 RID: 11300 RVA: 0x0000EA87 File Offset: 0x0000CC87
		public void UpdateState()
		{
		}

		// Token: 0x06002C25 RID: 11301 RVA: 0x0000EA89 File Offset: 0x0000CC89
		public bool IsLobbyButtonVisible()
		{
			return false;
		}

		// Token: 0x06002C26 RID: 11302 RVA: 0x0000EA8C File Offset: 0x0000CC8C
		public bool ShouldSendFetchEventRequest()
		{
			return false;
		}

		// Token: 0x06002C27 RID: 11303 RVA: 0x0000EA8F File Offset: 0x0000CC8F
		public bool IsInProgress()
		{
			return false;
		}

		// Token: 0x06002C28 RID: 11304 RVA: 0x0000EA92 File Offset: 0x0000CC92
		public bool ShouldShowEventPopup()
		{
			return false;
		}

		// Token: 0x06002C29 RID: 11305 RVA: 0x0000EA95 File Offset: 0x0000CC95
		public bool ShouldShowJoinPopup()
		{
			return false;
		}

		// Token: 0x06002C2A RID: 11306 RVA: 0x0000EA98 File Offset: 0x0000CC98
		public bool ShouldShowForceEventPopup()
		{
			return false;
		}

		// Token: 0x06002C2B RID: 11307 RVA: 0x0000EA9B File Offset: 0x0000CC9B
		public bool ShouldShowNoInternetConnection()
		{
			return false;
		}

		// Token: 0x06002C2C RID: 11308 RVA: 0x0000EA9E File Offset: 0x0000CC9E
		public bool ShouldShowForceJoinPopup()
		{
			return false;
		}

		// Token: 0x06002C2D RID: 11309 RVA: 0x0000EAA1 File Offset: 0x0000CCA1
		private bool IsFinished()
		{
			return false;
		}

		// Token: 0x06002C2E RID: 11310 RVA: 0x0000EAA4 File Offset: 0x0000CCA4
		public bool IsJoined()
		{
			return false;
		}

		// Token: 0x06002C2F RID: 11311 RVA: 0x0000EAA7 File Offset: 0x0000CCA7
		private bool IsClaimed()
		{
			return false;
		}

		// Token: 0x06002C30 RID: 11312 RVA: 0x0000EAAA File Offset: 0x0000CCAA
		public bool ShouldDownloadAssets()
		{
			return false;
		}

		// Token: 0x06002C31 RID: 11313 RVA: 0x0000EAAD File Offset: 0x0000CCAD
		public bool ShouldShowJoinTextLobbyIcon()
		{
			return false;
		}

		// Token: 0x06002C32 RID: 11314 RVA: 0x0000EAB0 File Offset: 0x0000CCB0
		public bool IsRemoteEnd()
		{
			return false;
		}

		// Token: 0x06002C33 RID: 11315 RVA: 0x0000EAB3 File Offset: 0x0000CCB3
		public bool IsNotIntroduced()
		{
			return false;
		}

		// Token: 0x06002C34 RID: 11316 RVA: 0x0000EAB6 File Offset: 0x0000CCB6
		public bool ShouldShowFinishedAlert()
		{
			return false;
		}

		// Token: 0x06002C35 RID: 11317 RVA: 0x0000EAB9 File Offset: 0x0000CCB9
		public bool IsStateEligibleToJoin()
		{
			return false;
		}

		// Token: 0x04001842 RID: 6210
		private TeamQuestService _teamQuestService;

		// Token: 0x04001843 RID: 6211
		private TeamQuestDataService _teamQuestDataService;

		// Token: 0x04001844 RID: 6212
		private IPlayerService _playerService;

		// Token: 0x04001845 RID: 6213
		private TeamQuestStateType _lastState;
	}
}
