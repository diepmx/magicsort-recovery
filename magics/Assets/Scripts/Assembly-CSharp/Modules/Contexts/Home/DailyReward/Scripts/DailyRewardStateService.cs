using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.DailyReward.Scripts
{
	// Token: 0x02000A58 RID: 2648
	public class DailyRewardStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x060059F6 RID: 23030 RVA: 0x0001D773 File Offset: 0x0001B973
		public DailyRewardStateService(IPlayerService playerService, RemoteConfigs remoteConfigs, DailyRewardDataService dataService, DailyRewardService service)
		{
		}

		// Token: 0x060059F7 RID: 23031 RVA: 0x0001D77B File Offset: 0x0001B97B
		public void Initialize()
		{
		}

		// Token: 0x060059F8 RID: 23032 RVA: 0x0001D77D File Offset: 0x0001B97D
		public void Dispose()
		{
		}

		// Token: 0x060059F9 RID: 23033 RVA: 0x0001D77F File Offset: 0x0001B97F
		private DailyRewardConfigModelV2 GetConfig()
		{
			return null;
		}

		// Token: 0x060059FA RID: 23034 RVA: 0x0002A5AC File Offset: 0x000287AC
		private DailyRewardStateType GetEventState()
		{
			return DailyRewardStateType.NoCachedEvent;
		}

		// Token: 0x060059FB RID: 23035 RVA: 0x0001D782 File Offset: 0x0001B982
		public bool ShouldFetchCurrentEvent()
		{
			return false;
		}

		// Token: 0x060059FC RID: 23036 RVA: 0x0001D785 File Offset: 0x0001B985
		public bool ShouldStartNewEvent()
		{
			return false;
		}

		// Token: 0x060059FD RID: 23037 RVA: 0x0001D788 File Offset: 0x0001B988
		public bool IsInProgress()
		{
			return false;
		}

		// Token: 0x060059FE RID: 23038 RVA: 0x0001D78B File Offset: 0x0001B98B
		public bool IsLobbyIconVisible()
		{
			return false;
		}

		// Token: 0x060059FF RID: 23039 RVA: 0x0001D78E File Offset: 0x0001B98E
		public bool ShouldShowAlertView()
		{
			return false;
		}

		// Token: 0x06005A00 RID: 23040 RVA: 0x0001D791 File Offset: 0x0001B991
		public bool IsNotIntroduced()
		{
			return false;
		}

		// Token: 0x06005A01 RID: 23041 RVA: 0x0001D794 File Offset: 0x0001B994
		public bool ShouldForceOpen()
		{
			return false;
		}

		// Token: 0x06005A02 RID: 23042 RVA: 0x0001D797 File Offset: 0x0001B997
		public bool IsTimeUp()
		{
			return false;
		}

		// Token: 0x0400338F RID: 13199
		private DailyRewardStateType _lastState;

		// Token: 0x04003390 RID: 13200
		private IPlayerService _playerService;

		// Token: 0x04003391 RID: 13201
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04003392 RID: 13202
		private DailyRewardDataService _dataService;

		// Token: 0x04003393 RID: 13203
		private DailyRewardService _service;
	}
}
