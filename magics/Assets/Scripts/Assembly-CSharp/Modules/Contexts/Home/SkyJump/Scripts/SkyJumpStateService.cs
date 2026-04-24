using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006B5 RID: 1717
	public class SkyJumpStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x060034F9 RID: 13561 RVA: 0x000118B1 File Offset: 0x0000FAB1
		public SkyJumpStateService(IPlayerService playerService, RemoteConfigs remoteConfigs, SkyJumpDataService hetpackRaceDataService, SkyJumpService skyJumpService)
		{
		}

		// Token: 0x060034FA RID: 13562 RVA: 0x000118B9 File Offset: 0x0000FAB9
		public void Initialize()
		{
		}

		// Token: 0x060034FB RID: 13563 RVA: 0x000118BB File Offset: 0x0000FABB
		public void Dispose()
		{
		}

		// Token: 0x060034FC RID: 13564 RVA: 0x000118BD File Offset: 0x0000FABD
		private SkyJumpConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x060034FD RID: 13565 RVA: 0x000299AC File Offset: 0x00027BAC
		public SkyJumpStateType GetEventState()
		{
			return SkyJumpStateType.Disable;
		}

		// Token: 0x060034FE RID: 13566 RVA: 0x000118C0 File Offset: 0x0000FAC0
		public bool CanJoinTournament()
		{
			return false;
		}

		// Token: 0x060034FF RID: 13567 RVA: 0x000118C3 File Offset: 0x0000FAC3
		public bool ShouldSendGetRequest()
		{
			return false;
		}

		// Token: 0x06003500 RID: 13568 RVA: 0x000118C6 File Offset: 0x0000FAC6
		public bool ShouldSendClaimRequest()
		{
			return false;
		}

		// Token: 0x06003501 RID: 13569 RVA: 0x000118C9 File Offset: 0x0000FAC9
		public bool CanIncreaseScore()
		{
			return false;
		}

		// Token: 0x06003502 RID: 13570 RVA: 0x000118CC File Offset: 0x0000FACC
		public bool CanFall()
		{
			return false;
		}

		// Token: 0x06003503 RID: 13571 RVA: 0x000118CF File Offset: 0x0000FACF
		public bool IsLobbyIconVisible()
		{
			return false;
		}

		// Token: 0x06003504 RID: 13572 RVA: 0x000118D2 File Offset: 0x0000FAD2
		public bool ShouldOpenJoinPopUpAutomaticallyOnLobbyReturn(out SkyJumpImpressionSource skyJumpImpressionSource)
		{
			skyJumpImpressionSource = SkyJumpImpressionSource.None;
			return false;
		}

		// Token: 0x06003505 RID: 13573 RVA: 0x000118DC File Offset: 0x0000FADC
		public bool ShouldOpenResultOnLobbyReturn(out SkyJumpImpressionSource skyJumpImpressionSource)
		{
			skyJumpImpressionSource = SkyJumpImpressionSource.None;
			return false;
		}

		// Token: 0x06003506 RID: 13574 RVA: 0x000118E6 File Offset: 0x0000FAE6
		public bool ShouldOpenStepIncreasedOnLobbyReturn(out SkyJumpImpressionSource skyJumpImpressionSource)
		{
			skyJumpImpressionSource = SkyJumpImpressionSource.None;
			return false;
		}

		// Token: 0x06003507 RID: 13575 RVA: 0x000118F0 File Offset: 0x0000FAF0
		public bool ShouldOpenAutomaticallyOnSessionStart(out SkyJumpImpressionSource skyJumpImpressionSource)
		{
			skyJumpImpressionSource = SkyJumpImpressionSource.None;
			return false;
		}

		// Token: 0x06003508 RID: 13576 RVA: 0x000299C4 File Offset: 0x00027BC4
		public SkyJumpPopUpState GetPopUpState()
		{
			return SkyJumpPopUpState.Disabled;
		}

		// Token: 0x06003509 RID: 13577 RVA: 0x000118FA File Offset: 0x0000FAFA
		public bool ShouldShowAreYouSure()
		{
			return false;
		}

		// Token: 0x0600350A RID: 13578 RVA: 0x000118FD File Offset: 0x0000FAFD
		public bool IsEventFinished()
		{
			return false;
		}

		// Token: 0x0600350B RID: 13579 RVA: 0x00011900 File Offset: 0x0000FB00
		public bool ShouldShowJoinPopup()
		{
			return false;
		}

		// Token: 0x0600350C RID: 13580 RVA: 0x00011903 File Offset: 0x0000FB03
		public bool CanShowJoinPopupForce()
		{
			return false;
		}

		// Token: 0x0600350D RID: 13581 RVA: 0x00011906 File Offset: 0x0000FB06
		public int GetLiveOpsStateForLevelEvent()
		{
			return 0;
		}

		// Token: 0x04001DD6 RID: 7638
		private SkyJumpStateType _lastState;

		// Token: 0x04001DD7 RID: 7639
		private IPlayerService _playerService;

		// Token: 0x04001DD8 RID: 7640
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04001DD9 RID: 7641
		private SkyJumpDataService _dataService;

		// Token: 0x04001DDA RID: 7642
		private SkyJumpService _skyJumpService;
	}
}
