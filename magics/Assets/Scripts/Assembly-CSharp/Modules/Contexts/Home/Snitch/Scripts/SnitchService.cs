using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Snitch.Scripts
{
	// Token: 0x0200065B RID: 1627
	public class SnitchService : IService, IInitializable, IDisposable, IDataInitializable, ILobbyShownService
	{
		// Token: 0x060030AE RID: 12462 RVA: 0x000100C6 File Offset: 0x0000E2C6
		public SnitchService(RemoteConfigs remoteConfigs, SnitchDataService dataService, IPlayerService playerService)
		{
		}

		// Token: 0x060030AF RID: 12463 RVA: 0x000100CE File Offset: 0x0000E2CE
		public void Initialize()
		{
		}

		// Token: 0x060030B0 RID: 12464 RVA: 0x000100D0 File Offset: 0x0000E2D0
		public void InitializeData()
		{
		}

		// Token: 0x060030B1 RID: 12465 RVA: 0x000100D2 File Offset: 0x0000E2D2
		public void Dispose()
		{
		}

		// Token: 0x060030B2 RID: 12466 RVA: 0x000100D4 File Offset: 0x0000E2D4
		public bool IsActive()
		{
			return false;
		}

		// Token: 0x060030B3 RID: 12467 RVA: 0x000100D7 File Offset: 0x0000E2D7
		public bool IsEligible()
		{
			return false;
		}

		// Token: 0x060030B4 RID: 12468 RVA: 0x000100DA File Offset: 0x0000E2DA
		public void TryResetProgress()
		{
		}

		// Token: 0x060030B5 RID: 12469 RVA: 0x000100DC File Offset: 0x0000E2DC
		public void TryIncreaseProgress()
		{
		}

		// Token: 0x060030B6 RID: 12470 RVA: 0x000100DE File Offset: 0x0000E2DE
		public int GetProgress()
		{
			return 0;
		}

		// Token: 0x060030B7 RID: 12471 RVA: 0x000100E1 File Offset: 0x0000E2E1
		public int GetClampedProgress()
		{
			return 0;
		}

		// Token: 0x060030B8 RID: 12472 RVA: 0x000100E4 File Offset: 0x0000E2E4
		public int GetTargetLevelProgress()
		{
			return 0;
		}

		// Token: 0x060030B9 RID: 12473 RVA: 0x000100E7 File Offset: 0x0000E2E7
		public bool IsFallbackPremiumHitActive()
		{
			return false;
		}

		// Token: 0x060030BA RID: 12474 RVA: 0x000100EA File Offset: 0x0000E2EA
		public bool IsWaterColorChangeActive()
		{
			return false;
		}

		// Token: 0x060030BB RID: 12475 RVA: 0x000100ED File Offset: 0x0000E2ED
		private SnitchConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x060030BC RID: 12476 RVA: 0x000100F0 File Offset: 0x0000E2F0
		public bool IsLobbyIconVisible()
		{
			return false;
		}

		// Token: 0x060030BD RID: 12477 RVA: 0x000100F3 File Offset: 0x0000E2F3
		private bool IsLobbyButtonProgressIncreased()
		{
			return false;
		}

		// Token: 0x060030BE RID: 12478 RVA: 0x000100F6 File Offset: 0x0000E2F6
		public int GetLastSeenLobbyButtonProgress()
		{
			return 0;
		}

		// Token: 0x060030BF RID: 12479 RVA: 0x000100F9 File Offset: 0x0000E2F9
		public void TrySetLastSeenLobbyButtonProgress()
		{
		}

		// Token: 0x060030C0 RID: 12480 RVA: 0x000100FB File Offset: 0x0000E2FB
		public bool ShouldShowAreYouSure()
		{
			return false;
		}

		// Token: 0x060030C1 RID: 12481 RVA: 0x000100FE File Offset: 0x0000E2FE
		public void MarkInfoPopUpAsIntroduced()
		{
		}

		// Token: 0x060030C2 RID: 12482 RVA: 0x00010100 File Offset: 0x0000E300
		public bool IsInfoPopUpIntroduced()
		{
			return false;
		}

		// Token: 0x060030C3 RID: 12483 RVA: 0x00010103 File Offset: 0x0000E303
		public void MarkLevelTutorialAsIntroduced()
		{
		}

		// Token: 0x060030C4 RID: 12484 RVA: 0x00010105 File Offset: 0x0000E305
		public bool ShouldShowLevelTutorial()
		{
			return false;
		}

		// Token: 0x060030C5 RID: 12485 RVA: 0x00010108 File Offset: 0x0000E308
		public bool ShouldShowCollectibleEarnAnimationOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x060030C6 RID: 12486 RVA: 0x0001010B File Offset: 0x0000E30B
		public bool ShouldAutoOpenPopUp()
		{
			return false;
		}

		// Token: 0x060030C7 RID: 12487 RVA: 0x0001010E File Offset: 0x0000E30E
		public void MarkEventShownInLifeTime()
		{
		}

		// Token: 0x060030C8 RID: 12488 RVA: 0x00010110 File Offset: 0x0000E310
		public bool IsLobbyShown()
		{
			return false;
		}

		// Token: 0x060030C9 RID: 12489 RVA: 0x00010113 File Offset: 0x0000E313
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x04001BA6 RID: 7078
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04001BA7 RID: 7079
		private SnitchDataService _dataService;

		// Token: 0x04001BA8 RID: 7080
		private IPlayerService _playerService;
	}
}
