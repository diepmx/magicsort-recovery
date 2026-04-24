using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MiniGame.Scripts
{
	// Token: 0x02000842 RID: 2114
	public class MiniGameStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x0600444A RID: 17482 RVA: 0x000167CE File Offset: 0x000149CE
		public MiniGameStateService(IPlayerService playerService, RemoteConfigs remoteConfigs, MiniGameDataService dataService, MiniGameService service)
		{
		}

		// Token: 0x0600444B RID: 17483 RVA: 0x000167D6 File Offset: 0x000149D6
		public void Initialize()
		{
		}

		// Token: 0x0600444C RID: 17484 RVA: 0x000167D8 File Offset: 0x000149D8
		public void Dispose()
		{
		}

		// Token: 0x0600444D RID: 17485 RVA: 0x000167DA File Offset: 0x000149DA
		private MiniGameConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x0600444E RID: 17486 RVA: 0x00029DFC File Offset: 0x00027FFC
		private MiniGameStateType GetEventState()
		{
			return MiniGameStateType.NoCachedEvent;
		}

		// Token: 0x0600444F RID: 17487 RVA: 0x000167DD File Offset: 0x000149DD
		public bool ShouldFetchCurrentEvent()
		{
			return false;
		}

		// Token: 0x06004450 RID: 17488 RVA: 0x000167E0 File Offset: 0x000149E0
		public bool ShouldStartNewEvent()
		{
			return false;
		}

		// Token: 0x06004451 RID: 17489 RVA: 0x000167E3 File Offset: 0x000149E3
		public bool IsInProgress()
		{
			return false;
		}

		// Token: 0x06004452 RID: 17490 RVA: 0x000167E6 File Offset: 0x000149E6
		public bool IsNotIntroduced()
		{
			return false;
		}

		// Token: 0x06004453 RID: 17491 RVA: 0x000167E9 File Offset: 0x000149E9
		public bool IsTimeUp()
		{
			return false;
		}

		// Token: 0x06004454 RID: 17492 RVA: 0x000167EC File Offset: 0x000149EC
		public bool IsLobbyIconVisible()
		{
			return false;
		}

		// Token: 0x06004455 RID: 17493 RVA: 0x000167EF File Offset: 0x000149EF
		public bool IsLobbyIconGoingToBeShown()
		{
			return false;
		}

		// Token: 0x040026F2 RID: 9970
		private MiniGameStateType _lastState;

		// Token: 0x040026F3 RID: 9971
		private IPlayerService _playerService;

		// Token: 0x040026F4 RID: 9972
		private RemoteConfigs _remoteConfigs;

		// Token: 0x040026F5 RID: 9973
		private MiniGameDataService _dataService;

		// Token: 0x040026F6 RID: 9974
		private MiniGameService _service;
	}
}
