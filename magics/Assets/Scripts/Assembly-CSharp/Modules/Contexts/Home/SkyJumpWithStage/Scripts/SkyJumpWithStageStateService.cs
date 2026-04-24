using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x0200067E RID: 1662
	public class SkyJumpWithStageStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x0600321F RID: 12831 RVA: 0x0001084C File Offset: 0x0000EA4C
		public SkyJumpWithStageStateService(IPlayerService playerService, RemoteConfigs remoteConfigs, SkyJumpWithStageDataService hetpackRaceDataService, SkyJumpWithStageService SkyJumpWithStageService)
		{
		}

		// Token: 0x06003220 RID: 12832 RVA: 0x00010854 File Offset: 0x0000EA54
		public void Initialize()
		{
		}

		// Token: 0x06003221 RID: 12833 RVA: 0x00010856 File Offset: 0x0000EA56
		public void Dispose()
		{
		}

		// Token: 0x06003222 RID: 12834 RVA: 0x00010858 File Offset: 0x0000EA58
		private SkyJumpWithStageConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x06003223 RID: 12835 RVA: 0x0002988C File Offset: 0x00027A8C
		public SkyJumpWithStageStateType GetEventState()
		{
			return SkyJumpWithStageStateType.Disable;
		}

		// Token: 0x06003224 RID: 12836 RVA: 0x0001085B File Offset: 0x0000EA5B
		public bool CanJoinTournament()
		{
			return false;
		}

		// Token: 0x06003225 RID: 12837 RVA: 0x0001085E File Offset: 0x0000EA5E
		public bool ShouldSendGetRequest()
		{
			return false;
		}

		// Token: 0x06003226 RID: 12838 RVA: 0x00010861 File Offset: 0x0000EA61
		public bool ShouldSendClaimRequest()
		{
			return false;
		}

		// Token: 0x06003227 RID: 12839 RVA: 0x00010864 File Offset: 0x0000EA64
		public bool CanIncreaseScore()
		{
			return false;
		}

		// Token: 0x06003228 RID: 12840 RVA: 0x00010867 File Offset: 0x0000EA67
		public bool CanFall()
		{
			return false;
		}

		// Token: 0x06003229 RID: 12841 RVA: 0x0001086A File Offset: 0x0000EA6A
		public bool IsLobbyIconVisible()
		{
			return false;
		}

		// Token: 0x0600322A RID: 12842 RVA: 0x0001086D File Offset: 0x0000EA6D
		public bool ShouldOpenJoinPopUpAutomaticallyOnLobbyReturn(out SkyJumpWithStageImpressionSource SkyJumpWithStageImpressionSource)
		{
			SkyJumpWithStageImpressionSource = SkyJumpWithStageImpressionSource.None;
			return false;
		}

		// Token: 0x0600322B RID: 12843 RVA: 0x00010877 File Offset: 0x0000EA77
		public bool ShouldOpenResultOnLobbyReturn(out SkyJumpWithStageImpressionSource SkyJumpWithStageImpressionSource)
		{
			SkyJumpWithStageImpressionSource = SkyJumpWithStageImpressionSource.None;
			return false;
		}

		// Token: 0x0600322C RID: 12844 RVA: 0x00010881 File Offset: 0x0000EA81
		public bool ShouldOpenStepIncreasedOnLobbyReturn(out SkyJumpWithStageImpressionSource SkyJumpWithStageImpressionSource)
		{
			SkyJumpWithStageImpressionSource = SkyJumpWithStageImpressionSource.None;
			return false;
		}

		// Token: 0x0600322D RID: 12845 RVA: 0x0001088B File Offset: 0x0000EA8B
		public bool ShouldOpenAutomaticallyOnSessionStart(out SkyJumpWithStageImpressionSource SkyJumpWithStageImpressionSource)
		{
			SkyJumpWithStageImpressionSource = SkyJumpWithStageImpressionSource.None;
			return false;
		}

		// Token: 0x0600322E RID: 12846 RVA: 0x000298A4 File Offset: 0x00027AA4
		public SkyJumpWithStagePopUpState GetPopUpState()
		{
			return SkyJumpWithStagePopUpState.Disabled;
		}

		// Token: 0x0600322F RID: 12847 RVA: 0x00010895 File Offset: 0x0000EA95
		public bool ShouldShowAreYouSure()
		{
			return false;
		}

		// Token: 0x06003230 RID: 12848 RVA: 0x00010898 File Offset: 0x0000EA98
		public bool IsEventFinished()
		{
			return false;
		}

		// Token: 0x06003231 RID: 12849 RVA: 0x0001089B File Offset: 0x0000EA9B
		public bool ShouldShowJoinPopup()
		{
			return false;
		}

		// Token: 0x06003232 RID: 12850 RVA: 0x0001089E File Offset: 0x0000EA9E
		public bool CanShowJoinPopupForce()
		{
			return false;
		}

		// Token: 0x06003233 RID: 12851 RVA: 0x000108A1 File Offset: 0x0000EAA1
		public int GetLiveOpsStateForLevelEvent()
		{
			return 0;
		}

		// Token: 0x04001C4C RID: 7244
		private SkyJumpWithStageStateType _lastState;

		// Token: 0x04001C4D RID: 7245
		private IPlayerService _playerService;

		// Token: 0x04001C4E RID: 7246
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04001C4F RID: 7247
		private SkyJumpWithStageDataService _dataService;

		// Token: 0x04001C50 RID: 7248
		private SkyJumpWithStageService _SkyJumpWithStageService;
	}
}
