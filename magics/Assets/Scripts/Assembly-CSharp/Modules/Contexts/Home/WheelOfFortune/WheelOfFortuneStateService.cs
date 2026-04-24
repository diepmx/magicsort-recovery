using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.WheelOfFortune
{
	// Token: 0x020004A6 RID: 1190
	public class WheelOfFortuneStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x0600218E RID: 8590 RVA: 0x0000B619 File Offset: 0x00009819
		public WheelOfFortuneStateService(WheelOfFortuneService wheelOfFortuneService, WheelOfFortuneDataService dataService, RemoteConfigs remoteConfigs, IPlayerService playerService)
		{
		}

		// Token: 0x0600218F RID: 8591 RVA: 0x0000B621 File Offset: 0x00009821
		public void Initialize()
		{
		}

		// Token: 0x06002190 RID: 8592 RVA: 0x0000B623 File Offset: 0x00009823
		public void Dispose()
		{
		}

		// Token: 0x06002191 RID: 8593 RVA: 0x0000B625 File Offset: 0x00009825
		private WheelOfFortuneConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x06002192 RID: 8594 RVA: 0x000290DC File Offset: 0x000272DC
		private WheelOfFortuneState GetEventState()
		{
			return WheelOfFortuneState.Disable;
		}

		// Token: 0x06002193 RID: 8595 RVA: 0x0000B628 File Offset: 0x00009828
		public bool IsLobbyIconVisible()
		{
			return false;
		}

		// Token: 0x06002194 RID: 8596 RVA: 0x0000B62B File Offset: 0x0000982B
		public bool IsInProgress()
		{
			return false;
		}

		// Token: 0x06002195 RID: 8597 RVA: 0x0000B62E File Offset: 0x0000982E
		public bool IsNotIntroduced()
		{
			return false;
		}

		// Token: 0x06002196 RID: 8598 RVA: 0x0000B631 File Offset: 0x00009831
		public bool ShouldShowAlertView()
		{
			return false;
		}

		// Token: 0x06002197 RID: 8599 RVA: 0x0000B634 File Offset: 0x00009834
		public bool ShouldOpenAutomaticallyOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x06002198 RID: 8600 RVA: 0x0000B637 File Offset: 0x00009837
		public bool ShouldEventFinish()
		{
			return false;
		}

		// Token: 0x06002199 RID: 8601 RVA: 0x0000B63A File Offset: 0x0000983A
		public bool IsClaimedAndTimeIsUp()
		{
			return false;
		}

		// Token: 0x0600219A RID: 8602 RVA: 0x0000B63D File Offset: 0x0000983D
		public bool ShouldStartNewEvent()
		{
			return false;
		}

		// Token: 0x0600219B RID: 8603 RVA: 0x0000B640 File Offset: 0x00009840
		public bool IsWheelOfFortuneEnabled()
		{
			return false;
		}

		// Token: 0x040011CC RID: 4556
		private WheelOfFortuneService _wheelOfFortuneService;

		// Token: 0x040011CD RID: 4557
		private WheelOfFortuneDataService _dataService;

		// Token: 0x040011CE RID: 4558
		private IPlayerService _playerService;

		// Token: 0x040011CF RID: 4559
		private RemoteConfigs _remoteConfigs;

		// Token: 0x040011D0 RID: 4560
		private WheelOfFortuneState _lastState;
	}
}
