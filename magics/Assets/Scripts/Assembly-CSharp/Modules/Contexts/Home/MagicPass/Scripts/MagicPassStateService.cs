using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MagicPass.Scripts
{
	// Token: 0x020008F0 RID: 2288
	public class MagicPassStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06004C01 RID: 19457 RVA: 0x00018D9B File Offset: 0x00016F9B
		public MagicPassStateService(IPlayerService playerService, RemoteConfigs remoteConfigs, MagicPassDataService dataService, MagicPassService service)
		{
		}

		// Token: 0x06004C02 RID: 19458 RVA: 0x00018DA3 File Offset: 0x00016FA3
		public void Initialize()
		{
		}

		// Token: 0x06004C03 RID: 19459 RVA: 0x00018DA5 File Offset: 0x00016FA5
		public void Dispose()
		{
		}

		// Token: 0x06004C04 RID: 19460 RVA: 0x00018DA7 File Offset: 0x00016FA7
		private MagicPassConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x06004C05 RID: 19461 RVA: 0x0002A0FC File Offset: 0x000282FC
		private MagicPassStateType GetEventState()
		{
			return MagicPassStateType.Disable;
		}

		// Token: 0x06004C06 RID: 19462 RVA: 0x00018DAA File Offset: 0x00016FAA
		public bool ShouldFetchCurrentEvent()
		{
			return false;
		}

		// Token: 0x06004C07 RID: 19463 RVA: 0x00018DAD File Offset: 0x00016FAD
		public bool ShouldStartNewEvent()
		{
			return false;
		}

		// Token: 0x06004C08 RID: 19464 RVA: 0x00018DB0 File Offset: 0x00016FB0
		public bool ShouldSendClaimRequest()
		{
			return false;
		}

		// Token: 0x06004C09 RID: 19465 RVA: 0x00018DB3 File Offset: 0x00016FB3
		public bool IsTimeUp()
		{
			return false;
		}

		// Token: 0x06004C0A RID: 19466 RVA: 0x00018DB6 File Offset: 0x00016FB6
		public bool IsInProgress()
		{
			return false;
		}

		// Token: 0x06004C0B RID: 19467 RVA: 0x00018DB9 File Offset: 0x00016FB9
		public bool IsNotIntroduced()
		{
			return false;
		}

		// Token: 0x04002B74 RID: 11124
		private MagicPassStateType _lastState;

		// Token: 0x04002B75 RID: 11125
		private IPlayerService _playerService;

		// Token: 0x04002B76 RID: 11126
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04002B77 RID: 11127
		private MagicPassService _service;

		// Token: 0x04002B78 RID: 11128
		private MagicPassDataService _dataService;
	}
}
