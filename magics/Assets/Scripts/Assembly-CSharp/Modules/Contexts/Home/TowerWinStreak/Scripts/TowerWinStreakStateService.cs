using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts
{
	// Token: 0x020004FD RID: 1277
	public class TowerWinStreakStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06002591 RID: 9617 RVA: 0x0000CBB7 File Offset: 0x0000ADB7
		public TowerWinStreakStateService(IPlayerService playerService, RemoteConfigs remoteConfigs, TowerWinStreakDataService towerWinStreakDataService, TowerWinStreakService towerWinStreakService)
		{
		}

		// Token: 0x06002592 RID: 9618 RVA: 0x0000CBBF File Offset: 0x0000ADBF
		public void Initialize()
		{
		}

		// Token: 0x06002593 RID: 9619 RVA: 0x0000CBC1 File Offset: 0x0000ADC1
		public void Dispose()
		{
		}

		// Token: 0x06002594 RID: 9620 RVA: 0x0000CBC3 File Offset: 0x0000ADC3
		private TowerWinStreakConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x06002595 RID: 9621 RVA: 0x0000CBC6 File Offset: 0x0000ADC6
		private bool IsBroomStreakEnabled()
		{
			return false;
		}

		// Token: 0x06002596 RID: 9622 RVA: 0x000291B4 File Offset: 0x000273B4
		public TowerWinStreakStateType GetEventState()
		{
			return TowerWinStreakStateType.NoCachedEvent;
		}

		// Token: 0x06002597 RID: 9623 RVA: 0x0000CBC9 File Offset: 0x0000ADC9
		public bool ShouldFetchCurrentEvent()
		{
			return false;
		}

		// Token: 0x06002598 RID: 9624 RVA: 0x0000CBCC File Offset: 0x0000ADCC
		public bool ShouldStartNewEvent()
		{
			return false;
		}

		// Token: 0x06002599 RID: 9625 RVA: 0x0000CBCF File Offset: 0x0000ADCF
		public bool IsLobbyIconVisible()
		{
			return false;
		}

		// Token: 0x0600259A RID: 9626 RVA: 0x0000CBD2 File Offset: 0x0000ADD2
		private bool IsLobbyIconVisibleAndNotIntroduced()
		{
			return false;
		}

		// Token: 0x0600259B RID: 9627 RVA: 0x0000CBD5 File Offset: 0x0000ADD5
		public bool CanIncreaseScore()
		{
			return false;
		}

		// Token: 0x0600259C RID: 9628 RVA: 0x0000CBD8 File Offset: 0x0000ADD8
		public bool CanResetScore()
		{
			return false;
		}

		// Token: 0x0600259D RID: 9629 RVA: 0x0000CBDB File Offset: 0x0000ADDB
		public bool ShouldShowBroomAnimationOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x0600259E RID: 9630 RVA: 0x0000CBDE File Offset: 0x0000ADDE
		public bool ShouldOpenAutomaticallyOnLobbyReturn(out TowerWinStreakSource towerWinStreakSource)
		{
			towerWinStreakSource = TowerWinStreakSource.None;
			return false;
		}

		// Token: 0x0600259F RID: 9631 RVA: 0x0000CBE8 File Offset: 0x0000ADE8
		public bool ShouldOpenAutomaticallyOnSessionStart(out TowerWinStreakSource towerWinStreakSource)
		{
			towerWinStreakSource = TowerWinStreakSource.None;
			return false;
		}

		// Token: 0x060025A0 RID: 9632 RVA: 0x0000CBF2 File Offset: 0x0000ADF2
		public bool ShouldShowForceHomeWelcoming()
		{
			return false;
		}

		// Token: 0x060025A1 RID: 9633 RVA: 0x0000CBF5 File Offset: 0x0000ADF5
		public bool ShouldShowTowerWinStreakBanner()
		{
			return false;
		}

		// Token: 0x060025A2 RID: 9634 RVA: 0x000291CC File Offset: 0x000273CC
		public TowerWinStreakPopUpState GetPopUpState()
		{
			return TowerWinStreakPopUpState.FirstShowEver;
		}

		// Token: 0x060025A3 RID: 9635 RVA: 0x0000CBF8 File Offset: 0x0000ADF8
		public bool ShouldShowInLevelStreakView()
		{
			return false;
		}

		// Token: 0x060025A4 RID: 9636 RVA: 0x0000CBFB File Offset: 0x0000ADFB
		public bool ShouldShowOnAreYouSure()
		{
			return false;
		}

		// Token: 0x04001419 RID: 5145
		private TowerWinStreakStateType _lastState;

		// Token: 0x0400141A RID: 5146
		private IPlayerService _playerService;

		// Token: 0x0400141B RID: 5147
		private RemoteConfigs _remoteConfigs;

		// Token: 0x0400141C RID: 5148
		private TowerWinStreakDataService _towerWinStreakDataService;

		// Token: 0x0400141D RID: 5149
		private TowerWinStreakService _towerWinStreakService;
	}
}
