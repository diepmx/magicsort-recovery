using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.ChampionsLeague.Services;
using Modules.Contexts.Home.Collection.Scripts;
using Modules.Infrastructure.AssetManagement;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Journey.Scripts
{
	// Token: 0x0200095A RID: 2394
	public class JourneyService : IRestartableService, IService, IInitializable, IDisposable, IDataInitializable
	{
		// Token: 0x06004FCB RID: 20427 RVA: 0x0001A079 File Offset: 0x00018279
		public JourneyService(RemoteConfigs remoteConfigs, IPlayerService playerService, AssetManager assetManager, ChampionsLeagueService championsLeagueService, CollectionService collectionService)
		{
		}

		// Token: 0x06004FCC RID: 20428 RVA: 0x0001A081 File Offset: 0x00018281
		public void Initialize()
		{
		}

		// Token: 0x06004FCD RID: 20429 RVA: 0x0001A083 File Offset: 0x00018283
		public void InitializeData()
		{
		}

		// Token: 0x06004FCE RID: 20430 RVA: 0x0001A085 File Offset: 0x00018285
		private void UpdateRewardsForCollection()
		{
		}

		// Token: 0x06004FCF RID: 20431 RVA: 0x0001A087 File Offset: 0x00018287
		private RewardModel GetBackoffRewardForBackType(int packType)
		{
			return null;
		}

		// Token: 0x06004FD0 RID: 20432 RVA: 0x0001A08A File Offset: 0x0001828A
		private void InitializeSelectedPosterId()
		{
		}

		// Token: 0x06004FD1 RID: 20433 RVA: 0x0001A08C File Offset: 0x0001828C
		private void CheckSelectedPosterIdExistInConfig()
		{
		}

		// Token: 0x06004FD2 RID: 20434 RVA: 0x0001A08E File Offset: 0x0001828E
		public string GetSelectedPosterId()
		{
			return null;
		}

		// Token: 0x06004FD3 RID: 20435 RVA: 0x0001A091 File Offset: 0x00018291
		public void SetSelectedPosterId(string posterId)
		{
		}

		// Token: 0x06004FD4 RID: 20436 RVA: 0x0001A093 File Offset: 0x00018293
		public bool HasRewards()
		{
			return false;
		}

		// Token: 0x06004FD5 RID: 20437 RVA: 0x0001A096 File Offset: 0x00018296
		public bool TryGetPoster(int level, out PosterViewModel posterViewModel)
		{
			posterViewModel = null;
			return false;
		}

		// Token: 0x06004FD6 RID: 20438 RVA: 0x0001A09C File Offset: 0x0001829C
		public PosterViewModel GetPosterViewModelById(string posterId)
		{
			return null;
		}

		// Token: 0x06004FD7 RID: 20439 RVA: 0x0001A09F File Offset: 0x0001829F
		private string GetLastUnlockedPosterId()
		{
			return null;
		}

		// Token: 0x06004FD8 RID: 20440 RVA: 0x0001A0A2 File Offset: 0x000182A2
		public bool TryGetRewards(int level, out List<RewardModel> rewardModel)
		{
			rewardModel = null;
			return false;
		}

		// Token: 0x06004FD9 RID: 20441 RVA: 0x0001A0A8 File Offset: 0x000182A8
		public string GetFallbackPosterId()
		{
			return null;
		}

		// Token: 0x06004FDA RID: 20442 RVA: 0x0001A0AB File Offset: 0x000182AB
		public string GetLoadingPosterId()
		{
			return null;
		}

		// Token: 0x06004FDB RID: 20443 RVA: 0x0001A0AE File Offset: 0x000182AE
		private void SendPosterTimeTrackingEvent()
		{
		}

		// Token: 0x06004FDC RID: 20444 RVA: 0x0001A0B0 File Offset: 0x000182B0
		private JourneyPosterConfig GetSmallestLevelConfig()
		{
			return null;
		}

		// Token: 0x06004FDD RID: 20445 RVA: 0x0001A0B3 File Offset: 0x000182B3
		public JourneyViewModel GetJourneyViewModel()
		{
			return null;
		}

		// Token: 0x06004FDE RID: 20446 RVA: 0x0001A0B6 File Offset: 0x000182B6
		public void OnLevelWin()
		{
		}

		// Token: 0x06004FDF RID: 20447 RVA: 0x0001A0B8 File Offset: 0x000182B8
		private void TryLoadPoster()
		{
		}

		// Token: 0x06004FE0 RID: 20448 RVA: 0x0001A0BA File Offset: 0x000182BA
		private void UpdateJourneyProgress()
		{
		}

		// Token: 0x06004FE1 RID: 20449 RVA: 0x0001A0BC File Offset: 0x000182BC
		private void GenerateAdditionalRewardsFromLoop()
		{
		}

		// Token: 0x06004FE2 RID: 20450 RVA: 0x0001A0BE File Offset: 0x000182BE
		private int GetPosterMaxLevel()
		{
			return 0;
		}

		// Token: 0x06004FE3 RID: 20451 RVA: 0x0001A0C1 File Offset: 0x000182C1
		private void PreDownloadPosters()
		{
		}

		// Token: 0x06004FE4 RID: 20452 RVA: 0x0001A0C3 File Offset: 0x000182C3
		private void PreDownloadAndLoadThumbnails()
		{
		}

		// Token: 0x06004FE5 RID: 20453 RVA: 0x0001A0C5 File Offset: 0x000182C5
		private void PreDownloadAndLoadSelectedPoster()
		{
		}

		// Token: 0x06004FE6 RID: 20454 RVA: 0x0001A0C7 File Offset: 0x000182C7
		public Task AwaitLoadingFallbackPoster()
		{
			return null;
		}

		// Token: 0x06004FE7 RID: 20455 RVA: 0x0001A0CA File Offset: 0x000182CA
		private List<IJourneyItemViewModel> MergeTwoModelsIntoIJourneyItemViewModelListSortedByLevel(JourneyRewardsConfig[] rewardsConfigs, JourneyLoopRewardsConfig journeyLoopRewardsConfig, JourneyPosterConfig[] journeyPosterConfigs)
		{
			return null;
		}

		// Token: 0x06004FE8 RID: 20456 RVA: 0x0001A0CD File Offset: 0x000182CD
		private List<IJourneyItemViewModel> TryGeneratePosterConfigs(int maxRewardLevel, int minLevel, JourneyPosterConfig[] journeyPosterConfigs)
		{
			return null;
		}

		// Token: 0x06004FE9 RID: 20457 RVA: 0x0001A0D0 File Offset: 0x000182D0
		private JourneyRewardsConfig[] TryGenerateLoopConfig(int levelBuffer, int highestLevel)
		{
			return null;
		}

		// Token: 0x06004FEA RID: 20458 RVA: 0x0001A0D3 File Offset: 0x000182D3
		private IJourneyItemViewModel CreateItemViewModel(JourneyRewardsConfig journeyRewardsConfig)
		{
			return null;
		}

		// Token: 0x06004FEB RID: 20459 RVA: 0x0001A0D6 File Offset: 0x000182D6
		private IJourneyItemViewModel CreateItemViewModel(JourneyPosterConfig journeyPosterConfig)
		{
			return null;
		}

		// Token: 0x06004FEC RID: 20460 RVA: 0x0001A0D9 File Offset: 0x000182D9
		public void Dispose()
		{
		}

		// Token: 0x04002DDC RID: 11740
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04002DDD RID: 11741
		private readonly IPlayerService _playerService;

		// Token: 0x04002DDE RID: 11742
		private readonly AssetManager _assetManager;

		// Token: 0x04002DDF RID: 11743
		private JourneyConfigModel _journeyConfigModel;

		// Token: 0x04002DE0 RID: 11744
		private JourneyViewModel _journeyViewModel;

		// Token: 0x04002DE1 RID: 11745
		private string _selectedPosterId;

		// Token: 0x04002DE2 RID: 11746
		private string _selectedPosterIdKey;

		// Token: 0x04002DE3 RID: 11747
		private int _loopedRewardIndex;

		// Token: 0x04002DE4 RID: 11748
		private JourneyPosterTimeTracker _journeyPosterTimeTracker;

		// Token: 0x04002DE5 RID: 11749
		private ChampionsLeagueService _championsLeagueService;

		// Token: 0x04002DE6 RID: 11750
		private CollectionService _collectionService;

		// Token: 0x04002DE7 RID: 11751
		private const string fallback_poster_id = "poster1";

		// Token: 0x04002DE8 RID: 11752
		private const string loading_poster_id = "poster_loading";

		// Token: 0x04002DE9 RID: 11753
		private const int poster_download_range = 20;
	}
}
