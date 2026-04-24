using System;
using Modules.Contexts.Application.Player.Scripts;

namespace Modules.Contexts.Home.DuckFestival.Scripts
{
	// Token: 0x02000A22 RID: 2594
	public class DuckFestivalStateService
	{
		// Token: 0x060057CC RID: 22476 RVA: 0x0001CB6E File Offset: 0x0001AD6E
		public DuckFestivalStateService(DuckFestivalDataService dataService, IPlayerService playerService, DuckFestivalService duckFestivalService)
		{
		}

		// Token: 0x060057CD RID: 22477 RVA: 0x0002A4EC File Offset: 0x000286EC
		private DuckFestivalStateType GetState()
		{
			return DuckFestivalStateType.Disable;
		}

		// Token: 0x060057CE RID: 22478 RVA: 0x0001CB76 File Offset: 0x0001AD76
		public bool ShouldSendGetLeaderboardRequest()
		{
			return false;
		}

		// Token: 0x060057CF RID: 22479 RVA: 0x0001CB79 File Offset: 0x0001AD79
		public bool ShouldShowLobbyIcon()
		{
			return false;
		}

		// Token: 0x060057D0 RID: 22480 RVA: 0x0001CB7C File Offset: 0x0001AD7C
		public bool IsEventActive()
		{
			return false;
		}

		// Token: 0x060057D1 RID: 22481 RVA: 0x0001CB7F File Offset: 0x0001AD7F
		public bool ShouldShowLobbyRewardText()
		{
			return false;
		}

		// Token: 0x060057D2 RID: 22482 RVA: 0x0001CB82 File Offset: 0x0001AD82
		public bool CanEarnScore()
		{
			return false;
		}

		// Token: 0x060057D3 RID: 22483 RVA: 0x0001CB85 File Offset: 0x0001AD85
		public bool ShouldForceIntroduce()
		{
			return false;
		}

		// Token: 0x060057D4 RID: 22484 RVA: 0x0002A504 File Offset: 0x00028704
		public DuckFestivalPopupStateType GetPopupState()
		{
			return DuckFestivalPopupStateType.Disable;
		}

		// Token: 0x060057D5 RID: 22485 RVA: 0x0001CB88 File Offset: 0x0001AD88
		public bool ShouldSendPreJoinRequest()
		{
			return false;
		}

		// Token: 0x060057D6 RID: 22486 RVA: 0x0001CB8B File Offset: 0x0001AD8B
		public bool ShouldSendJoinRequest()
		{
			return false;
		}

		// Token: 0x060057D7 RID: 22487 RVA: 0x0001CB8E File Offset: 0x0001AD8E
		public void UpdateState()
		{
		}

		// Token: 0x060057D8 RID: 22488 RVA: 0x0001CB90 File Offset: 0x0001AD90
		public bool CanClaim()
		{
			return false;
		}

		// Token: 0x060057D9 RID: 22489 RVA: 0x0001CB93 File Offset: 0x0001AD93
		public bool IsDisabled()
		{
			return false;
		}

		// Token: 0x04003239 RID: 12857
		private readonly DuckFestivalDataService _dataService;

		// Token: 0x0400323A RID: 12858
		private readonly DuckFestivalService _duckFestivalService;

		// Token: 0x0400323B RID: 12859
		private readonly IPlayerService _playerService;

		// Token: 0x0400323C RID: 12860
		private DuckFestivalStateType _cacheState;
	}
}
