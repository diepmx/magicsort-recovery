using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Ads.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.GamePlay.PlayOn.Scripts.PlayOnWithRewarded
{
	// Token: 0x02000348 RID: 840
	public class PlayOnWithRewardedService : IService, IInitializable, IDisposable, IDataInitializable
	{
		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x00006469 File Offset: 0x00004669
		// (set) Token: 0x06001149 RID: 4425 RVA: 0x00006471 File Offset: 0x00004671
		public bool IsEligible { get; private set; }

		// Token: 0x0600114A RID: 4426 RVA: 0x0000647A File Offset: 0x0000467A
		public PlayOnWithRewardedService(RemoteTimeService remoteTimeService, PlayOnWithRewardedDataService dataService, IPlayerService playerService, RemoteConfigs remoteConfigs)
		{
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x00006482 File Offset: 0x00004682
		public void Initialize()
		{
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x00006484 File Offset: 0x00004684
		public void Dispose()
		{
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x00006486 File Offset: 0x00004686
		public void InitializeData()
		{
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x00006488 File Offset: 0x00004688
		private void OnLevelStuck()
		{
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x0000648A File Offset: 0x0000468A
		public bool IsPlayOnWithRewardedEnabled()
		{
			return false;
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x0000648D File Offset: 0x0000468D
		private bool CanUsePlayOnWithRewarded()
		{
			return false;
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x0002839C File Offset: 0x0002659C
		public PlayOnWithRewardedVariantType GetPlayOnWithRewardedVariant()
		{
			return PlayOnWithRewardedVariantType.AddExtraBottle;
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x00006490 File Offset: 0x00004690
		public void RewardedAdWatched()
		{
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x00006492 File Offset: 0x00004692
		private void ResetWatchedAdCountInStuck()
		{
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x00006494 File Offset: 0x00004694
		public void IncreaseWatchedAdCountInStuck()
		{
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x00006496 File Offset: 0x00004696
		public int GetWatchedAdCountInStuck()
		{
			return 0;
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x00006499 File Offset: 0x00004699
		public bool PlayOnRequirementsSatisfied()
		{
			return false;
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x0000649C File Offset: 0x0000469C
		public List<PlayOnBehaviourType> GetPlayOnBehaviours()
		{
			return null;
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x000283B4 File Offset: 0x000265B4
		public PlayOnBehaviourType GetDefaultPlayOnBehaviour()
		{
			return PlayOnBehaviourType.ExtraBottle;
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x0000649F File Offset: 0x0000469F
		public int GetTargetAdWatchCount()
		{
			return 0;
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x000064A2 File Offset: 0x000046A2
		private void TryResetDailyWatchCount()
		{
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x000064A4 File Offset: 0x000046A4
		public bool ShouldShowRewarded()
		{
			return false;
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x000064A7 File Offset: 0x000046A7
		private PlayOnRewardedConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x04000995 RID: 2453
		private AdService _adService;

		// Token: 0x04000996 RID: 2454
		private readonly IPlayerService _playerService;

		// Token: 0x04000997 RID: 2455
		private readonly RemoteTimeService _remoteTimeService;

		// Token: 0x04000998 RID: 2456
		private readonly RemoteConfigs _remoteConfigs;

		// Token: 0x04000999 RID: 2457
		private readonly PlayOnWithRewardedDataService _dataService;

		// Token: 0x0400099A RID: 2458
		private int _watchedAdCountInStuck;
	}
}
