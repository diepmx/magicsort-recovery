using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.JetpackRace.Scripts
{
	// Token: 0x020009B9 RID: 2489
	public class JetpackRaceStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x060053F2 RID: 21490 RVA: 0x0001B6D1 File Offset: 0x000198D1
		public JetpackRaceStateService(IPlayerService playerService, RemoteConfigs remoteConfigs, JetpackRaceDataService hetpackRaceDataService, JetpackRaceService jetpackRaceService)
		{
		}

		// Token: 0x060053F3 RID: 21491 RVA: 0x0001B6D9 File Offset: 0x000198D9
		public void Initialize()
		{
		}

		// Token: 0x060053F4 RID: 21492 RVA: 0x0001B6DB File Offset: 0x000198DB
		public void Dispose()
		{
		}

		// Token: 0x060053F5 RID: 21493 RVA: 0x0001B6DD File Offset: 0x000198DD
		private JetpackRaceConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x060053F6 RID: 21494 RVA: 0x0002A39C File Offset: 0x0002859C
		public JetpackRaceStateType GetEventState()
		{
			return JetpackRaceStateType.Disable;
		}

		// Token: 0x060053F7 RID: 21495 RVA: 0x0001B6E0 File Offset: 0x000198E0
		public bool CanOpenPopUp()
		{
			return false;
		}

		// Token: 0x060053F8 RID: 21496 RVA: 0x0001B6E3 File Offset: 0x000198E3
		public bool ShouldSendGetRequest()
		{
			return false;
		}

		// Token: 0x060053F9 RID: 21497 RVA: 0x0001B6E6 File Offset: 0x000198E6
		public bool ShouldSendClaimRequest()
		{
			return false;
		}

		// Token: 0x060053FA RID: 21498 RVA: 0x0001B6E9 File Offset: 0x000198E9
		public bool CanResetScore()
		{
			return false;
		}

		// Token: 0x060053FB RID: 21499 RVA: 0x0001B6EC File Offset: 0x000198EC
		public bool CanIncreaseScore()
		{
			return false;
		}

		// Token: 0x060053FC RID: 21500 RVA: 0x0001B6EF File Offset: 0x000198EF
		public bool IsLobbyIconVisible()
		{
			return false;
		}

		// Token: 0x060053FD RID: 21501 RVA: 0x0001B6F2 File Offset: 0x000198F2
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x060053FE RID: 21502 RVA: 0x0001B6F5 File Offset: 0x000198F5
		private bool IsLobbyIconVisibleAndNotIntroduced()
		{
			return false;
		}

		// Token: 0x060053FF RID: 21503 RVA: 0x0001B6F8 File Offset: 0x000198F8
		public bool ShouldShowCollectibleEarnAnimationOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x06005400 RID: 21504 RVA: 0x0001B6FB File Offset: 0x000198FB
		public bool ShouldOpenAutomaticallyOnLobbyReturn(out JetpackRaceImpressionSource jetpackRaceImpressionSource)
		{
			jetpackRaceImpressionSource = JetpackRaceImpressionSource.None;
			return false;
		}

		// Token: 0x06005401 RID: 21505 RVA: 0x0001B705 File Offset: 0x00019905
		public bool ShouldOpenAutomaticallyOnSessionStart(out JetpackRaceImpressionSource jetpackRaceImpressionSource)
		{
			jetpackRaceImpressionSource = JetpackRaceImpressionSource.None;
			return false;
		}

		// Token: 0x06005402 RID: 21506 RVA: 0x0001B70F File Offset: 0x0001990F
		public bool ShouldShowJetpackRaceBanner()
		{
			return false;
		}

		// Token: 0x06005403 RID: 21507 RVA: 0x0002A3B4 File Offset: 0x000285B4
		public JetpackRacePopUpState GetPopUpState()
		{
			return JetpackRacePopUpState.Disabled;
		}

		// Token: 0x06005404 RID: 21508 RVA: 0x0001B712 File Offset: 0x00019912
		public bool ShouldShowAreYouSure()
		{
			return false;
		}

		// Token: 0x06005405 RID: 21509 RVA: 0x0001B715 File Offset: 0x00019915
		public bool ShouldShowJoinPopup()
		{
			return false;
		}

		// Token: 0x06005406 RID: 21510 RVA: 0x0001B718 File Offset: 0x00019918
		public bool CanShowJoinPopupForce()
		{
			return false;
		}

		// Token: 0x06005407 RID: 21511 RVA: 0x0001B71B File Offset: 0x0001991B
		public bool IsInProgressState()
		{
			return false;
		}

		// Token: 0x06005408 RID: 21512 RVA: 0x0001B71E File Offset: 0x0001991E
		public int GetLiveOpsStateForLevelEvent()
		{
			return 0;
		}

		// Token: 0x04003032 RID: 12338
		private JetpackRaceStateType _lastState;

		// Token: 0x04003033 RID: 12339
		private IPlayerService _playerService;

		// Token: 0x04003034 RID: 12340
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04003035 RID: 12341
		private JetpackRaceDataService _jetpackRaceDataService;

		// Token: 0x04003036 RID: 12342
		private JetpackRaceService _jetpackRaceService;
	}
}
