using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005EC RID: 1516
	public class TeamArenaStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06002DE8 RID: 11752 RVA: 0x0000F422 File Offset: 0x0000D622
		public TeamArenaStateService(TeamArenaService service, TeamArenaDataService dataService, IPlayerService playerService, RemoteConfigs remoteConfigs)
		{
		}

		// Token: 0x06002DE9 RID: 11753 RVA: 0x0000F42A File Offset: 0x0000D62A
		public void Initialize()
		{
		}

		// Token: 0x06002DEA RID: 11754 RVA: 0x0000F42C File Offset: 0x0000D62C
		public void Dispose()
		{
		}

		// Token: 0x06002DEB RID: 11755 RVA: 0x0000F42E File Offset: 0x0000D62E
		public void UpdateState()
		{
		}

		// Token: 0x06002DEC RID: 11756 RVA: 0x00029604 File Offset: 0x00027804
		public TeamArenaStateType GetState()
		{
			return TeamArenaStateType.Disabled;
		}

		// Token: 0x06002DED RID: 11757 RVA: 0x0000F430 File Offset: 0x0000D630
		private TeamArenaConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x06002DEE RID: 11758 RVA: 0x0000F433 File Offset: 0x0000D633
		public bool ShouldGetEvent()
		{
			return false;
		}

		// Token: 0x06002DEF RID: 11759 RVA: 0x0000F436 File Offset: 0x0000D636
		public bool ShouldShowLobbyIcon()
		{
			return false;
		}

		// Token: 0x06002DF0 RID: 11760 RVA: 0x0000F439 File Offset: 0x0000D639
		public bool ShouldShowEventPopup()
		{
			return false;
		}

		// Token: 0x06002DF1 RID: 11761 RVA: 0x0000F43C File Offset: 0x0000D63C
		public bool ShouldShowJoinPopupForce()
		{
			return false;
		}

		// Token: 0x06002DF2 RID: 11762 RVA: 0x0000F43F File Offset: 0x0000D63F
		public bool ShouldShowForceEventPopup()
		{
			return false;
		}

		// Token: 0x06002DF3 RID: 11763 RVA: 0x0000F442 File Offset: 0x0000D642
		public bool ShouldShowJoinPopup()
		{
			return false;
		}

		// Token: 0x06002DF4 RID: 11764 RVA: 0x0000F445 File Offset: 0x0000D645
		public bool ShouldShowWarningLeaveTeam()
		{
			return false;
		}

		// Token: 0x0400198C RID: 6540
		private readonly TeamArenaService _service;

		// Token: 0x0400198D RID: 6541
		private readonly TeamArenaDataService _dataService;

		// Token: 0x0400198E RID: 6542
		private readonly IPlayerService _playerService;

		// Token: 0x0400198F RID: 6543
		private readonly RemoteConfigs _remoteConfigs;

		// Token: 0x04001990 RID: 6544
		private TeamArenaStateType _lastState;
	}
}
