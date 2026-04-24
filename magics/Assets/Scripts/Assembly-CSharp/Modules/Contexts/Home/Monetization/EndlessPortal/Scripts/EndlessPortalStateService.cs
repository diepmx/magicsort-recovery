using System;
using Modules.Contexts.Application.Ads.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts
{
	// Token: 0x020007FE RID: 2046
	public class EndlessPortalStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x0600411A RID: 16666 RVA: 0x000155BC File Offset: 0x000137BC
		public EndlessPortalStateService(IPlayerService playerService, RemoteConfigs remoteConfigs, EndlessPortalService endlessPortalService, AdService adService)
		{
		}

		// Token: 0x0600411B RID: 16667 RVA: 0x000155C4 File Offset: 0x000137C4
		public void Initialize()
		{
		}

		// Token: 0x0600411C RID: 16668 RVA: 0x000155C6 File Offset: 0x000137C6
		public void Dispose()
		{
		}

		// Token: 0x0600411D RID: 16669 RVA: 0x000155C8 File Offset: 0x000137C8
		private EndlessPortalV2ConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x0600411E RID: 16670 RVA: 0x00029D54 File Offset: 0x00027F54
		private EndlessPortalStateType GetState()
		{
			return EndlessPortalStateType.Disable;
		}

		// Token: 0x0600411F RID: 16671 RVA: 0x000155CB File Offset: 0x000137CB
		public bool ShouldSendGetRequest()
		{
			return false;
		}

		// Token: 0x06004120 RID: 16672 RVA: 0x000155CE File Offset: 0x000137CE
		public bool ShouldSendClaimRequest()
		{
			return false;
		}

		// Token: 0x06004121 RID: 16673 RVA: 0x000155D1 File Offset: 0x000137D1
		public bool ShouldShowLobbyIcon()
		{
			return false;
		}

		// Token: 0x06004122 RID: 16674 RVA: 0x000155D4 File Offset: 0x000137D4
		public bool ShouldForceOpenPopup()
		{
			return false;
		}

		// Token: 0x06004123 RID: 16675 RVA: 0x000155D7 File Offset: 0x000137D7
		public void UpdateState()
		{
		}

		// Token: 0x04002518 RID: 9496
		private IPlayerService _playerService;

		// Token: 0x04002519 RID: 9497
		private RemoteConfigs _remoteConfigs;

		// Token: 0x0400251A RID: 9498
		private EndlessPortalService _endlessPortalService;

		// Token: 0x0400251B RID: 9499
		private EndlessPortalStateType _lastState;

		// Token: 0x0400251C RID: 9500
		private AdService _adService;
	}
}
