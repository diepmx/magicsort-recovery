using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Monetization.WatchAndWin.Scripts
{
	// Token: 0x0200077D RID: 1917
	public class WatchAndWinStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06003C7D RID: 15485 RVA: 0x00013E39 File Offset: 0x00012039
		public WatchAndWinStateService(WatchAndWinService watchAndWinService, RemoteConfigs remoteConfigs, IPopUpService popUpService, IPlayerService playerService)
		{
		}

		// Token: 0x06003C7E RID: 15486 RVA: 0x00013E41 File Offset: 0x00012041
		public void Initialize()
		{
		}

		// Token: 0x06003C7F RID: 15487 RVA: 0x00013E43 File Offset: 0x00012043
		public void Dispose()
		{
		}

		// Token: 0x06003C80 RID: 15488 RVA: 0x00013E45 File Offset: 0x00012045
		public WatchAndWinConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x06003C81 RID: 15489 RVA: 0x00029BBC File Offset: 0x00027DBC
		private WatchAndWinState GetState()
		{
			return WatchAndWinState.Disable;
		}

		// Token: 0x06003C82 RID: 15490 RVA: 0x00013E48 File Offset: 0x00012048
		public bool ShouldSendGetRequest()
		{
			return false;
		}

		// Token: 0x06003C83 RID: 15491 RVA: 0x00013E4B File Offset: 0x0001204B
		public bool CanShowWatchAndWin()
		{
			return false;
		}

		// Token: 0x06003C84 RID: 15492 RVA: 0x00013E4E File Offset: 0x0001204E
		public void UpdateState()
		{
		}

		// Token: 0x06003C85 RID: 15493 RVA: 0x00013E50 File Offset: 0x00012050
		public bool IsWatchAndWinEnabled()
		{
			return false;
		}

		// Token: 0x06003C86 RID: 15494 RVA: 0x00013E53 File Offset: 0x00012053
		private bool IsEnabledFromBackendAdConfigModel()
		{
			return false;
		}

		// Token: 0x06003C87 RID: 15495 RVA: 0x00013E56 File Offset: 0x00012056
		public bool CanOpenPopupAfterReward()
		{
			return false;
		}

		// Token: 0x040022B0 RID: 8880
		private readonly WatchAndWinService _watchAndWinService;

		// Token: 0x040022B1 RID: 8881
		private readonly IPlayerService _playerService;

		// Token: 0x040022B2 RID: 8882
		private readonly RemoteConfigs _remoteConfigs;

		// Token: 0x040022B3 RID: 8883
		private readonly IPopUpService _popUpService;

		// Token: 0x040022B4 RID: 8884
		private WatchAndWinState _lastState;
	}
}
