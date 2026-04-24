using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x02000885 RID: 2181
	public class MagicStreakStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x060046A2 RID: 18082 RVA: 0x000171C8 File Offset: 0x000153C8
		public MagicStreakStateService(IPlayerService playerService, RemoteConfigs remoteConfigs, MagicStreakDataService dataService, MagicStreakService magicStreakService)
		{
		}

		// Token: 0x060046A3 RID: 18083 RVA: 0x000171D0 File Offset: 0x000153D0
		public void Initialize()
		{
		}

		// Token: 0x060046A4 RID: 18084 RVA: 0x000171D2 File Offset: 0x000153D2
		public void Dispose()
		{
		}

		// Token: 0x060046A5 RID: 18085 RVA: 0x000171D4 File Offset: 0x000153D4
		private MagicStreakTournamentConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x060046A6 RID: 18086 RVA: 0x00029F04 File Offset: 0x00028104
		private MagicStreakStateType GetState()
		{
			return MagicStreakStateType.Disable;
		}

		// Token: 0x060046A7 RID: 18087 RVA: 0x000171D7 File Offset: 0x000153D7
		private bool IsFinishedBeforeIntroduction()
		{
			return false;
		}

		// Token: 0x060046A8 RID: 18088 RVA: 0x000171DA File Offset: 0x000153DA
		public bool ShouldSendGetRequest()
		{
			return false;
		}

		// Token: 0x060046A9 RID: 18089 RVA: 0x000171DD File Offset: 0x000153DD
		public bool ShouldSendClaimRequest()
		{
			return false;
		}

		// Token: 0x060046AA RID: 18090 RVA: 0x000171E0 File Offset: 0x000153E0
		public bool ShouldIncreaseScore()
		{
			return false;
		}

		// Token: 0x060046AB RID: 18091 RVA: 0x000171E3 File Offset: 0x000153E3
		public bool ShouldForceOpen()
		{
			return false;
		}

		// Token: 0x060046AC RID: 18092 RVA: 0x000171E6 File Offset: 0x000153E6
		public bool ShouldShowLobbyIcon()
		{
			return false;
		}

		// Token: 0x060046AD RID: 18093 RVA: 0x000171E9 File Offset: 0x000153E9
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x060046AE RID: 18094 RVA: 0x000171EC File Offset: 0x000153EC
		public bool CanEarnTournamentScore()
		{
			return false;
		}

		// Token: 0x060046AF RID: 18095 RVA: 0x00029F1C File Offset: 0x0002811C
		public MagicStreakTournamentPopupStateType GetPopupState()
		{
			return MagicStreakTournamentPopupStateType.Disable;
		}

		// Token: 0x060046B0 RID: 18096 RVA: 0x000171EF File Offset: 0x000153EF
		public bool ShouldSendStat()
		{
			return false;
		}

		// Token: 0x060046B1 RID: 18097 RVA: 0x000171F2 File Offset: 0x000153F2
		public int GetLiveOpsStateForLevelEvent()
		{
			return 0;
		}

		// Token: 0x04002858 RID: 10328
		private IPlayerService _playerService;

		// Token: 0x04002859 RID: 10329
		private RemoteConfigs _remoteConfigs;

		// Token: 0x0400285A RID: 10330
		private MagicStreakDataService _dataService;

		// Token: 0x0400285B RID: 10331
		private MagicStreakService _magicStreakService;
	}
}
