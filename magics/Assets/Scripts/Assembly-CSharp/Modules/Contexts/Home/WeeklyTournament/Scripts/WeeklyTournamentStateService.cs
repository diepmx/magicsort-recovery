using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts
{
	// Token: 0x020004DB RID: 1243
	public class WeeklyTournamentStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x060023E6 RID: 9190 RVA: 0x0000C20E File Offset: 0x0000A40E
		public WeeklyTournamentStateService(IPlayerService playerService, RemoteConfigs remoteConfigs, WeeklyTournamentDataService weeklyTournamentDataService, WeeklyTournamentService weeklyTournamentService)
		{
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x0000C216 File Offset: 0x0000A416
		public void Initialize()
		{
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x0000C218 File Offset: 0x0000A418
		public void OnDataCorrupted()
		{
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x0000C21A File Offset: 0x0000A41A
		public void Dispose()
		{
		}

		// Token: 0x060023EA RID: 9194 RVA: 0x0000C21C File Offset: 0x0000A41C
		public WeeklyTournamentConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x060023EB RID: 9195 RVA: 0x0000C21F File Offset: 0x0000A41F
		public void UpdateLeaderboardState()
		{
		}

		// Token: 0x060023EC RID: 9196 RVA: 0x00029124 File Offset: 0x00027324
		private WeeklyTournamentStateType GetLeaderboardState()
		{
			return WeeklyTournamentStateType.InProgress;
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x0000C221 File Offset: 0x0000A421
		public bool ShouldSendGetLeaderboardRequest()
		{
			return false;
		}

		// Token: 0x060023EE RID: 9198 RVA: 0x0000C224 File Offset: 0x0000A424
		public bool IsVisible()
		{
			return false;
		}

		// Token: 0x060023EF RID: 9199 RVA: 0x0000C227 File Offset: 0x0000A427
		public bool IsUnlocked()
		{
			return false;
		}

		// Token: 0x060023F0 RID: 9200 RVA: 0x0000C22A File Offset: 0x0000A42A
		public bool CanIncreaseScore()
		{
			return false;
		}

		// Token: 0x060023F1 RID: 9201 RVA: 0x0000C22D File Offset: 0x0000A42D
		public bool ShouldHideLeaderboardTimer()
		{
			return false;
		}

		// Token: 0x060023F2 RID: 9202 RVA: 0x0000C230 File Offset: 0x0000A430
		public bool IsResultState()
		{
			return false;
		}

		// Token: 0x060023F3 RID: 9203 RVA: 0x0000C233 File Offset: 0x0000A433
		public bool IsLeaderboardEntitySelectable()
		{
			return false;
		}

		// Token: 0x060023F4 RID: 9204 RVA: 0x0000C236 File Offset: 0x0000A436
		public bool IsResultStateNotIntroduced()
		{
			return false;
		}

		// Token: 0x060023F5 RID: 9205 RVA: 0x0000C239 File Offset: 0x0000A439
		public bool ShouldOpenAutomaticallyOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x060023F6 RID: 9206 RVA: 0x0000C23C File Offset: 0x0000A43C
		public bool ShouldOpenAutomaticallyOnSessionStart()
		{
			return false;
		}

		// Token: 0x060023F7 RID: 9207 RVA: 0x0000C23F File Offset: 0x0000A43F
		public bool ShouldShowNewFeatureAlertView()
		{
			return false;
		}

		// Token: 0x060023F8 RID: 9208 RVA: 0x0000C242 File Offset: 0x0000A442
		public bool IsNotIntroducedAndVisible()
		{
			return false;
		}

		// Token: 0x060023F9 RID: 9209 RVA: 0x0000C245 File Offset: 0x0000A445
		public int GetLiveOpsStateForLevelEvent()
		{
			return 0;
		}

		// Token: 0x04001330 RID: 4912
		private WeeklyTournamentStateType _lastState;

		// Token: 0x04001331 RID: 4913
		private IPlayerService _playerService;

		// Token: 0x04001332 RID: 4914
		private WeeklyTournamentDataService _weeklyTournamentDataService;

		// Token: 0x04001333 RID: 4915
		private WeeklyTournamentService _weeklyTournamentService;

		// Token: 0x04001334 RID: 4916
		private RemoteConfigs _remoteConfigs;
	}
}
