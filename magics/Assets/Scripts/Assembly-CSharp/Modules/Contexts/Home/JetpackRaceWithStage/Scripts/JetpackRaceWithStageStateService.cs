using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts
{
	// Token: 0x0200098A RID: 2442
	public class JetpackRaceWithStageStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x060051C1 RID: 20929 RVA: 0x0001AA9D File Offset: 0x00018C9D
		public JetpackRaceWithStageStateService(IPlayerService playerService, RemoteConfigs remoteConfigs, JetpackRaceWithStageDataService jetpackRaceDataService, JetpackRaceWithStageService jetpackRaceWithStageService)
		{
		}

		// Token: 0x060051C2 RID: 20930 RVA: 0x0001AAA5 File Offset: 0x00018CA5
		public void Initialize()
		{
		}

		// Token: 0x060051C3 RID: 20931 RVA: 0x0001AAA7 File Offset: 0x00018CA7
		public void Dispose()
		{
		}

		// Token: 0x060051C4 RID: 20932 RVA: 0x0001AAA9 File Offset: 0x00018CA9
		private JetpackRaceWithStageConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x060051C5 RID: 20933 RVA: 0x0002A2DC File Offset: 0x000284DC
		public JetpackRaceWithStageStateType GetEventState()
		{
			return JetpackRaceWithStageStateType.Disable;
		}

		// Token: 0x060051C6 RID: 20934 RVA: 0x0001AAAC File Offset: 0x00018CAC
		public bool CanOpenPopUp()
		{
			return false;
		}

		// Token: 0x060051C7 RID: 20935 RVA: 0x0001AAAF File Offset: 0x00018CAF
		public bool ShouldSendGetRequest()
		{
			return false;
		}

		// Token: 0x060051C8 RID: 20936 RVA: 0x0001AAB2 File Offset: 0x00018CB2
		public bool ShouldSendClaimRequest()
		{
			return false;
		}

		// Token: 0x060051C9 RID: 20937 RVA: 0x0001AAB5 File Offset: 0x00018CB5
		public bool CanResetScore()
		{
			return false;
		}

		// Token: 0x060051CA RID: 20938 RVA: 0x0001AAB8 File Offset: 0x00018CB8
		public bool CanIncreaseScore()
		{
			return false;
		}

		// Token: 0x060051CB RID: 20939 RVA: 0x0001AABB File Offset: 0x00018CBB
		public bool IsLobbyIconVisible()
		{
			return false;
		}

		// Token: 0x060051CC RID: 20940 RVA: 0x0001AABE File Offset: 0x00018CBE
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x060051CD RID: 20941 RVA: 0x0001AAC1 File Offset: 0x00018CC1
		private bool IsLobbyIconVisibleAndNotIntroduced()
		{
			return false;
		}

		// Token: 0x060051CE RID: 20942 RVA: 0x0001AAC4 File Offset: 0x00018CC4
		public bool ShouldShowCollectibleEarnAnimationOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x060051CF RID: 20943 RVA: 0x0001AAC7 File Offset: 0x00018CC7
		public bool ShouldOpenAutomaticallyOnLobbyReturn(out JetpackRaceWithStageImpressionSource jetpackRaceWithStageImpressionSource)
		{
			jetpackRaceWithStageImpressionSource = JetpackRaceWithStageImpressionSource.None;
			return false;
		}

		// Token: 0x060051D0 RID: 20944 RVA: 0x0001AAD1 File Offset: 0x00018CD1
		public bool ShouldOpenAutomaticallyOnSessionStart(out JetpackRaceWithStageImpressionSource jetpackRaceWithStageImpressionSource)
		{
			jetpackRaceWithStageImpressionSource = JetpackRaceWithStageImpressionSource.None;
			return false;
		}

		// Token: 0x060051D1 RID: 20945 RVA: 0x0001AADB File Offset: 0x00018CDB
		public bool ShouldShowJetpackRaceWithStageBanner()
		{
			return false;
		}

		// Token: 0x060051D2 RID: 20946 RVA: 0x0002A2F4 File Offset: 0x000284F4
		public JetpackRaceWithStagePopUpState GetPopUpState()
		{
			return JetpackRaceWithStagePopUpState.Disabled;
		}

		// Token: 0x060051D3 RID: 20947 RVA: 0x0001AADE File Offset: 0x00018CDE
		public bool ShouldShowAreYouSure()
		{
			return false;
		}

		// Token: 0x060051D4 RID: 20948 RVA: 0x0001AAE1 File Offset: 0x00018CE1
		public bool ShouldShowJoinPopup()
		{
			return false;
		}

		// Token: 0x060051D5 RID: 20949 RVA: 0x0001AAE4 File Offset: 0x00018CE4
		public bool CanShowJoinPopupForce()
		{
			return false;
		}

		// Token: 0x060051D6 RID: 20950 RVA: 0x0001AAE7 File Offset: 0x00018CE7
		public bool IsInProgressState()
		{
			return false;
		}

		// Token: 0x060051D7 RID: 20951 RVA: 0x0001AAEA File Offset: 0x00018CEA
		public int GetLiveOpsStateForLevelEvent()
		{
			return 0;
		}

		// Token: 0x04002EFC RID: 12028
		private JetpackRaceWithStageStateType _lastState;

		// Token: 0x04002EFD RID: 12029
		private IPlayerService _playerService;

		// Token: 0x04002EFE RID: 12030
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04002EFF RID: 12031
		private JetpackRaceWithStageDataService _jetpackRaceWithStageDataService;

		// Token: 0x04002F00 RID: 12032
		private JetpackRaceWithStageService _jetpackRaceWithStageService;
	}
}
