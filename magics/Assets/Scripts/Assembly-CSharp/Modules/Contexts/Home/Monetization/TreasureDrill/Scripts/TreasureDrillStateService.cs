using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts
{
	// Token: 0x02000799 RID: 1945
	public class TreasureDrillStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06003DAB RID: 15787 RVA: 0x000144B9 File Offset: 0x000126B9
		public TreasureDrillStateService(TreasureDrillService treasureDrillService, TreasureDrillDataService dataService, RemoteConfigs remoteConfigs, IPlayerService playerService)
		{
		}

		// Token: 0x06003DAC RID: 15788 RVA: 0x000144C1 File Offset: 0x000126C1
		public void Initialize()
		{
		}

		// Token: 0x06003DAD RID: 15789 RVA: 0x000144C3 File Offset: 0x000126C3
		public void Dispose()
		{
		}

		// Token: 0x06003DAE RID: 15790 RVA: 0x000144C5 File Offset: 0x000126C5
		public bool CanIncreaseTaskProgress()
		{
			return false;
		}

		// Token: 0x06003DAF RID: 15791 RVA: 0x000144C8 File Offset: 0x000126C8
		private TreasureDrillConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x06003DB0 RID: 15792 RVA: 0x000144CB File Offset: 0x000126CB
		public bool ShouldOpenAutomaticallyOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x06003DB1 RID: 15793 RVA: 0x000144CE File Offset: 0x000126CE
		public bool IsNotIntroduced()
		{
			return false;
		}

		// Token: 0x06003DB2 RID: 15794 RVA: 0x000144D1 File Offset: 0x000126D1
		public bool ShouldEventFinish()
		{
			return false;
		}

		// Token: 0x06003DB3 RID: 15795 RVA: 0x00029C04 File Offset: 0x00027E04
		public TreasureDrillState GetEventState()
		{
			return TreasureDrillState.Disable;
		}

		// Token: 0x06003DB4 RID: 15796 RVA: 0x000144D4 File Offset: 0x000126D4
		public bool IsInProgress()
		{
			return false;
		}

		// Token: 0x06003DB5 RID: 15797 RVA: 0x000144D7 File Offset: 0x000126D7
		public bool IsLobbyIconVisible()
		{
			return false;
		}

		// Token: 0x06003DB6 RID: 15798 RVA: 0x000144DA File Offset: 0x000126DA
		public bool ShouldFetchCurrentEvent()
		{
			return false;
		}

		// Token: 0x06003DB7 RID: 15799 RVA: 0x000144DD File Offset: 0x000126DD
		public bool ShouldStartNewEvent()
		{
			return false;
		}

		// Token: 0x06003DB8 RID: 15800 RVA: 0x000144E0 File Offset: 0x000126E0
		private bool IsEventFinishedWithoutClaimableSteps()
		{
			return false;
		}

		// Token: 0x06003DB9 RID: 15801 RVA: 0x000144E3 File Offset: 0x000126E3
		public bool ShouldShowAlertView()
		{
			return false;
		}

		// Token: 0x06003DBA RID: 15802 RVA: 0x000144E6 File Offset: 0x000126E6
		public bool IsLobbyIconGoingToBeShown()
		{
			return false;
		}

		// Token: 0x04002330 RID: 9008
		private TreasureDrillService _treasureDrillService;

		// Token: 0x04002331 RID: 9009
		private TreasureDrillDataService _dataService;

		// Token: 0x04002332 RID: 9010
		private IPlayerService _playerService;

		// Token: 0x04002333 RID: 9011
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04002334 RID: 9012
		private TreasureDrillState _lastState;
	}
}
