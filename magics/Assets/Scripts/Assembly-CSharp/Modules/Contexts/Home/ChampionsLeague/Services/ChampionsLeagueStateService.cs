using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.ChampionsLeague.Services
{
	// Token: 0x02000AEC RID: 2796
	public class ChampionsLeagueStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06005F04 RID: 24324 RVA: 0x0001EE1F File Offset: 0x0001D01F
		public ChampionsLeagueStateService(IPlayerService playerService, RemoteConfigs remoteConfigs, ChampionsLeagueDataService championsLeagueDataService)
		{
		}

		// Token: 0x06005F05 RID: 24325 RVA: 0x0001EE27 File Offset: 0x0001D027
		public void Initialize()
		{
		}

		// Token: 0x06005F06 RID: 24326 RVA: 0x0001EE29 File Offset: 0x0001D029
		public void Dispose()
		{
		}

		// Token: 0x06005F07 RID: 24327 RVA: 0x0002A7A4 File Offset: 0x000289A4
		private ChampionsLeagueState GetState()
		{
			return ChampionsLeagueState.Disabled;
		}

		// Token: 0x06005F08 RID: 24328 RVA: 0x0001EE2B File Offset: 0x0001D02B
		public bool IsLobbyButtonVisible()
		{
			return false;
		}

		// Token: 0x06005F09 RID: 24329 RVA: 0x0001EE2E File Offset: 0x0001D02E
		public bool ShouldSendPreJoinRequest()
		{
			return false;
		}

		// Token: 0x06005F0A RID: 24330 RVA: 0x0001EE31 File Offset: 0x0001D031
		public bool ShouldSendGetScoreRequest()
		{
			return false;
		}

		// Token: 0x06005F0B RID: 24331 RVA: 0x0001EE34 File Offset: 0x0001D034
		public bool ShouldSendJoinRequest()
		{
			return false;
		}

		// Token: 0x06005F0C RID: 24332 RVA: 0x0001EE37 File Offset: 0x0001D037
		public bool ShouldSendGetLeaderboardRequest()
		{
			return false;
		}

		// Token: 0x06005F0D RID: 24333 RVA: 0x0001EE3A File Offset: 0x0001D03A
		public bool ShouldPlayPlayButtonCrownAnimation()
		{
			return false;
		}

		// Token: 0x06005F0E RID: 24334 RVA: 0x0001EE3D File Offset: 0x0001D03D
		public bool CanIncreaseLeaderboardScore()
		{
			return false;
		}

		// Token: 0x06005F0F RID: 24335 RVA: 0x0001EE40 File Offset: 0x0001D040
		public bool IsInPreJoin()
		{
			return false;
		}

		// Token: 0x06005F10 RID: 24336 RVA: 0x0001EE43 File Offset: 0x0001D043
		public bool IsJoined()
		{
			return false;
		}

		// Token: 0x06005F11 RID: 24337 RVA: 0x0001EE46 File Offset: 0x0001D046
		public bool IsClaimed()
		{
			return false;
		}

		// Token: 0x06005F12 RID: 24338 RVA: 0x0001EE49 File Offset: 0x0001D049
		public bool IsDisabled()
		{
			return false;
		}

		// Token: 0x06005F13 RID: 24339 RVA: 0x0001EE4C File Offset: 0x0001D04C
		public bool CanShowLeaderboardPopup()
		{
			return false;
		}

		// Token: 0x06005F14 RID: 24340 RVA: 0x0001EE4F File Offset: 0x0001D04F
		public bool IsInLocalTimeFinishedClaimable()
		{
			return false;
		}

		// Token: 0x06005F15 RID: 24341 RVA: 0x0001EE52 File Offset: 0x0001D052
		public bool CanShowLeaderboardResult()
		{
			return false;
		}

		// Token: 0x06005F16 RID: 24342 RVA: 0x0001EE55 File Offset: 0x0001D055
		public bool CanShowClaimButton()
		{
			return false;
		}

		// Token: 0x06005F17 RID: 24343 RVA: 0x0001EE58 File Offset: 0x0001D058
		private bool IsFeatureEnabled()
		{
			return false;
		}

		// Token: 0x06005F18 RID: 24344 RVA: 0x0001EE5B File Offset: 0x0001D05B
		public bool ShouldShowCollectibleEarnAnimationOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x0400371E RID: 14110
		private readonly IPlayerService _playerService;

		// Token: 0x0400371F RID: 14111
		private readonly RemoteConfigs _remoteConfigs;

		// Token: 0x04003720 RID: 14112
		private readonly ChampionsLeagueDataService _championsLeagueDataService;
	}
}
