using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.BroomStreak.Scripts
{
	// Token: 0x02000B01 RID: 2817
	public class BroomStreakStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x0600608A RID: 24714 RVA: 0x0001F7EE File Offset: 0x0001D9EE
		public BroomStreakStateService(IPlayerService playerService, RemoteConfigs remoteConfigs, BroomStreakDataService broomStreakDataService, BroomStreakService broomStreakService)
		{
		}

		// Token: 0x0600608B RID: 24715 RVA: 0x0001F7F6 File Offset: 0x0001D9F6
		public void Initialize()
		{
		}

		// Token: 0x0600608C RID: 24716 RVA: 0x0001F7F8 File Offset: 0x0001D9F8
		public void Dispose()
		{
		}

		// Token: 0x0600608D RID: 24717 RVA: 0x0001F7FA File Offset: 0x0001D9FA
		private BroomStreakConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x0600608E RID: 24718 RVA: 0x0002A7EC File Offset: 0x000289EC
		public BroomStreakStateType GetEventState()
		{
			return BroomStreakStateType.NoCachedEvent;
		}

		// Token: 0x0600608F RID: 24719 RVA: 0x0001F7FD File Offset: 0x0001D9FD
		public bool ShouldFetchCurrentEvent()
		{
			return false;
		}

		// Token: 0x06006090 RID: 24720 RVA: 0x0001F800 File Offset: 0x0001DA00
		public bool ShouldStartNewEvent()
		{
			return false;
		}

		// Token: 0x06006091 RID: 24721 RVA: 0x0001F803 File Offset: 0x0001DA03
		public bool IsLobbyIconVisible()
		{
			return false;
		}

		// Token: 0x06006092 RID: 24722 RVA: 0x0001F806 File Offset: 0x0001DA06
		private bool IsLobbyIconVisibleAndNotIntroduced()
		{
			return false;
		}

		// Token: 0x06006093 RID: 24723 RVA: 0x0001F809 File Offset: 0x0001DA09
		public bool CanIncreaseScore()
		{
			return false;
		}

		// Token: 0x06006094 RID: 24724 RVA: 0x0001F80C File Offset: 0x0001DA0C
		public bool CanResetScore()
		{
			return false;
		}

		// Token: 0x06006095 RID: 24725 RVA: 0x0001F80F File Offset: 0x0001DA0F
		public bool ShouldShowBroomAnimationOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x06006096 RID: 24726 RVA: 0x0001F812 File Offset: 0x0001DA12
		public bool ShouldOpenAutomaticallyOnLobbyReturn(out BroomStreakSource broomStreakSource)
		{
			broomStreakSource = BroomStreakSource.None;
			return false;
		}

		// Token: 0x06006097 RID: 24727 RVA: 0x0001F81C File Offset: 0x0001DA1C
		public bool ShouldOpenAutomaticallyOnSessionStart(out BroomStreakSource broomStreakSource)
		{
			broomStreakSource = BroomStreakSource.None;
			return false;
		}

		// Token: 0x06006098 RID: 24728 RVA: 0x0001F826 File Offset: 0x0001DA26
		public bool ShouldShowForceHomeWelcoming()
		{
			return false;
		}

		// Token: 0x06006099 RID: 24729 RVA: 0x0001F829 File Offset: 0x0001DA29
		public bool ShouldShowBroomStreakBanner()
		{
			return false;
		}

		// Token: 0x0600609A RID: 24730 RVA: 0x0002A804 File Offset: 0x00028A04
		public BroomStreakPopUpState GetPopUpState()
		{
			return BroomStreakPopUpState.FirstShowEver;
		}

		// Token: 0x0600609B RID: 24731 RVA: 0x0001F82C File Offset: 0x0001DA2C
		public bool ShouldShowInLevelStreakView()
		{
			return false;
		}

		// Token: 0x0600609C RID: 24732 RVA: 0x0001F82F File Offset: 0x0001DA2F
		public bool ShouldShowOnAreYouSure()
		{
			return false;
		}

		// Token: 0x0600609D RID: 24733 RVA: 0x0001F832 File Offset: 0x0001DA32
		public bool ShouldShowFailAnimationOnTryAgain(int lastScoreBeforeFail)
		{
			return false;
		}

		// Token: 0x0600609E RID: 24734 RVA: 0x0001F835 File Offset: 0x0001DA35
		public bool CanGetScoreForMagicLab()
		{
			return false;
		}

		// Token: 0x0600609F RID: 24735 RVA: 0x0001F838 File Offset: 0x0001DA38
		public int GetLiveOpsStateForLevelEvent()
		{
			return 0;
		}

		// Token: 0x040037D3 RID: 14291
		private BroomStreakStateType _lastState;

		// Token: 0x040037D4 RID: 14292
		private IPlayerService _playerService;

		// Token: 0x040037D5 RID: 14293
		private RemoteConfigs _remoteConfigs;

		// Token: 0x040037D6 RID: 14294
		private BroomStreakDataService _broomStreakDataService;

		// Token: 0x040037D7 RID: 14295
		private BroomStreakService _broomStreakService;
	}
}
