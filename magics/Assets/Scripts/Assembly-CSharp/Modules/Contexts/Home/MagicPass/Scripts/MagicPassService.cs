using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Contexts.Home.Collection.Scripts;
using Modules.Contexts.Home.MagicPass.Scripts.UI;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MagicPass.Scripts
{
	// Token: 0x020008EE RID: 2286
	public class MagicPassService : IRestartableService, IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable, ILobbyShownService
	{
		// Token: 0x06004B8A RID: 19338 RVA: 0x00018C51 File Offset: 0x00016E51
		public MagicPassService(MagicPassDataService dataService, MagicPassStateService stateService, MagicPassRemoteService remoteService, CustomUpdater customUpdater, RemoteConfigs remoteConfigs, IPlayerService playerService, SyncService syncService, IAPService iapService, RewardService rewardService, InventoryService inventoryService, CollectionService collectionService, TeamChatService teamChatService)
		{
		}

		// Token: 0x06004B8B RID: 19339 RVA: 0x00018C59 File Offset: 0x00016E59
		public void Initialize()
		{
		}

		// Token: 0x06004B8C RID: 19340 RVA: 0x00018C5B File Offset: 0x00016E5B
		public void InitializeData()
		{
		}

		// Token: 0x06004B8D RID: 19341 RVA: 0x00018C5D File Offset: 0x00016E5D
		public void Dispose()
		{
		}

		// Token: 0x06004B8E RID: 19342 RVA: 0x00018C5F File Offset: 0x00016E5F
		public void IntervalUpdate()
		{
		}

		// Token: 0x06004B8F RID: 19343 RVA: 0x00018C61 File Offset: 0x00016E61
		public void TryFetchCurrentEvent()
		{
		}

		// Token: 0x06004B90 RID: 19344 RVA: 0x00018C63 File Offset: 0x00016E63
		private void FetchCurrentEvent()
		{
		}

		// Token: 0x06004B91 RID: 19345 RVA: 0x00018C65 File Offset: 0x00016E65
		private void TryStartNewEvent(MagicPassEventInfoResponse response)
		{
		}

		// Token: 0x06004B92 RID: 19346 RVA: 0x00018C67 File Offset: 0x00016E67
		private void SendClaimEventRequest()
		{
		}

		// Token: 0x06004B93 RID: 19347 RVA: 0x00018C69 File Offset: 0x00016E69
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x06004B94 RID: 19348 RVA: 0x00018C6C File Offset: 0x00016E6C
		public long GetFinishTime()
		{
			return 0L;
		}

		// Token: 0x06004B95 RID: 19349 RVA: 0x0002A0B4 File Offset: 0x000282B4
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06004B96 RID: 19350 RVA: 0x0002A0CC File Offset: 0x000282CC
		private DateTime ConvertToUtc(long time)
		{
			return default(DateTime);
		}

		// Token: 0x06004B97 RID: 19351 RVA: 0x00018C70 File Offset: 0x00016E70
		public string GetEventId()
		{
			return null;
		}

		// Token: 0x06004B98 RID: 19352 RVA: 0x00018C73 File Offset: 0x00016E73
		public long GetStartTimeAsUnix()
		{
			return 0L;
		}

		// Token: 0x06004B99 RID: 19353 RVA: 0x00018C77 File Offset: 0x00016E77
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x06004B9A RID: 19354 RVA: 0x00018C7A File Offset: 0x00016E7A
		public bool IsEventIntroducedEverInLifeTime()
		{
			return false;
		}

		// Token: 0x06004B9B RID: 19355 RVA: 0x00018C7D File Offset: 0x00016E7D
		public void MarkEventIntroducedEverInLifeTime()
		{
		}

		// Token: 0x06004B9C RID: 19356 RVA: 0x00018C7F File Offset: 0x00016E7F
		public bool IsIntroduced()
		{
			return false;
		}

		// Token: 0x06004B9D RID: 19357 RVA: 0x00018C82 File Offset: 0x00016E82
		public void MarkAsIntroduced()
		{
		}

		// Token: 0x06004B9E RID: 19358 RVA: 0x00018C84 File Offset: 0x00016E84
		public bool IsEligible()
		{
			return false;
		}

		// Token: 0x06004B9F RID: 19359 RVA: 0x00018C87 File Offset: 0x00016E87
		public bool IsClaimedLocally()
		{
			return false;
		}

		// Token: 0x06004BA0 RID: 19360 RVA: 0x00018C8A File Offset: 0x00016E8A
		public void ResetProgress()
		{
		}

		// Token: 0x06004BA1 RID: 19361 RVA: 0x00018C8C File Offset: 0x00016E8C
		private MagicPassConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x06004BA2 RID: 19362 RVA: 0x00018C8F File Offset: 0x00016E8F
		public IAPConfigModel GetIAPConfigModel()
		{
			return null;
		}

		// Token: 0x06004BA3 RID: 19363 RVA: 0x00018C92 File Offset: 0x00016E92
		public Dictionary<string, IAPConfigModel> GetUniqueIAPConfigModels()
		{
			return null;
		}

		// Token: 0x06004BA4 RID: 19364 RVA: 0x00018C95 File Offset: 0x00016E95
		public Task<bool> ActivatePass(MagicPassActivationSource activationSource)
		{
			return null;
		}

		// Token: 0x06004BA5 RID: 19365 RVA: 0x0002A0E4 File Offset: 0x000282E4
		private IAPContext GetContext(MagicPassActivationSource source)
		{
			return IAPContext.None;
		}

		// Token: 0x06004BA6 RID: 19366 RVA: 0x00018C98 File Offset: 0x00016E98
		public void MarkPassAsActivated()
		{
		}

		// Token: 0x06004BA7 RID: 19367 RVA: 0x00018C9A File Offset: 0x00016E9A
		public bool IsPassActivated()
		{
			return false;
		}

		// Token: 0x06004BA8 RID: 19368 RVA: 0x00018C9D File Offset: 0x00016E9D
		public void TryIncreaseProgress(LevelDifficultyType levelDifficulty)
		{
		}

		// Token: 0x06004BA9 RID: 19369 RVA: 0x00018C9F File Offset: 0x00016E9F
		public void AddKey(int keyCount)
		{
		}

		// Token: 0x06004BAA RID: 19370 RVA: 0x00018CA1 File Offset: 0x00016EA1
		public int GetKeyCount()
		{
			return 0;
		}

		// Token: 0x06004BAB RID: 19371 RVA: 0x00018CA4 File Offset: 0x00016EA4
		public int GetLastSeenKeyCount()
		{
			return 0;
		}

		// Token: 0x06004BAC RID: 19372 RVA: 0x00018CA7 File Offset: 0x00016EA7
		public int GetLastSeenLobbyButtonKeyCount()
		{
			return 0;
		}

		// Token: 0x06004BAD RID: 19373 RVA: 0x00018CAA File Offset: 0x00016EAA
		public int GetKeyIncreaseCountByLevel(int level)
		{
			return 0;
		}

		// Token: 0x06004BAE RID: 19374 RVA: 0x00018CAD File Offset: 0x00016EAD
		private int GetKeyIncreaseCountByLevelDifficulty(LevelDifficultyType difficulty)
		{
			return 0;
		}

		// Token: 0x06004BAF RID: 19375 RVA: 0x00018CB0 File Offset: 0x00016EB0
		public List<MagicPassStepModel> GetDefaultSteps()
		{
			return null;
		}

		// Token: 0x06004BB0 RID: 19376 RVA: 0x00018CB3 File Offset: 0x00016EB3
		private MagicPassStepModel GetCurrentStepModel()
		{
			return null;
		}

		// Token: 0x06004BB1 RID: 19377 RVA: 0x00018CB6 File Offset: 0x00016EB6
		private MagicPassStepModel GetLastSeenStepModel()
		{
			return null;
		}

		// Token: 0x06004BB2 RID: 19378 RVA: 0x00018CB9 File Offset: 0x00016EB9
		private MagicPassStepModel GetStepModel(int step)
		{
			return null;
		}

		// Token: 0x06004BB3 RID: 19379 RVA: 0x00018CBC File Offset: 0x00016EBC
		public int GetDefaultStepsCount()
		{
			return 0;
		}

		// Token: 0x06004BB4 RID: 19380 RVA: 0x00018CBF File Offset: 0x00016EBF
		public int GetCurrentStep()
		{
			return 0;
		}

		// Token: 0x06004BB5 RID: 19381 RVA: 0x00018CC2 File Offset: 0x00016EC2
		private int GetLastSeenStep()
		{
			return 0;
		}

		// Token: 0x06004BB6 RID: 19382 RVA: 0x00018CC5 File Offset: 0x00016EC5
		private int GetStepByKeyCount(int keyCount)
		{
			return 0;
		}

		// Token: 0x06004BB7 RID: 19383 RVA: 0x00018CC8 File Offset: 0x00016EC8
		private int GetCurrentStepProgress()
		{
			return 0;
		}

		// Token: 0x06004BB8 RID: 19384 RVA: 0x00018CCB File Offset: 0x00016ECB
		private int GetLastSeenStepProgress()
		{
			return 0;
		}

		// Token: 0x06004BB9 RID: 19385 RVA: 0x00018CCE File Offset: 0x00016ECE
		private int GetStepProgressByKeyCount(int keyCount)
		{
			return 0;
		}

		// Token: 0x06004BBA RID: 19386 RVA: 0x00018CD1 File Offset: 0x00016ED1
		private int GetCurrentStepMaxProgress()
		{
			return 0;
		}

		// Token: 0x06004BBB RID: 19387 RVA: 0x00018CD4 File Offset: 0x00016ED4
		private int GetLastSeenStepMaxProgress()
		{
			return 0;
		}

		// Token: 0x06004BBC RID: 19388 RVA: 0x00018CD7 File Offset: 0x00016ED7
		private bool AllDefaultStepsCompleted()
		{
			return false;
		}

		// Token: 0x06004BBD RID: 19389 RVA: 0x00018CDA File Offset: 0x00016EDA
		private bool AllLastSeenDefaultStepsCompleted()
		{
			return false;
		}

		// Token: 0x06004BBE RID: 19390 RVA: 0x00018CDD File Offset: 0x00016EDD
		public int GetVaultStepsCount()
		{
			return 0;
		}

		// Token: 0x06004BBF RID: 19391 RVA: 0x00018CE0 File Offset: 0x00016EE0
		public int GetVaultStepKeyCount()
		{
			return 0;
		}

		// Token: 0x06004BC0 RID: 19392 RVA: 0x00018CE3 File Offset: 0x00016EE3
		private int GetVaultStepCoinAmount()
		{
			return 0;
		}

		// Token: 0x06004BC1 RID: 19393 RVA: 0x00018CE6 File Offset: 0x00016EE6
		public int GetCurrentVaultCoinAmount()
		{
			return 0;
		}

		// Token: 0x06004BC2 RID: 19394 RVA: 0x00018CE9 File Offset: 0x00016EE9
		public int GetLastSeenVaultCoinAmount()
		{
			return 0;
		}

		// Token: 0x06004BC3 RID: 19395 RVA: 0x00018CEC File Offset: 0x00016EEC
		private int GetVaultCoinAmountByStep(int step)
		{
			return 0;
		}

		// Token: 0x06004BC4 RID: 19396 RVA: 0x00018CEF File Offset: 0x00016EEF
		private int GetMaxVaultCoinAmount()
		{
			return 0;
		}

		// Token: 0x06004BC5 RID: 19397 RVA: 0x00018CF2 File Offset: 0x00016EF2
		private bool AllVaultStepsCompleted()
		{
			return false;
		}

		// Token: 0x06004BC6 RID: 19398 RVA: 0x00018CF5 File Offset: 0x00016EF5
		private bool AllLastSeenVaultStepsCompleted()
		{
			return false;
		}

		// Token: 0x06004BC7 RID: 19399 RVA: 0x00018CF8 File Offset: 0x00016EF8
		private bool IsFreeStepClaimed(int step)
		{
			return false;
		}

		// Token: 0x06004BC8 RID: 19400 RVA: 0x00018CFB File Offset: 0x00016EFB
		private bool IsPaidStepClaimed(int step)
		{
			return false;
		}

		// Token: 0x06004BC9 RID: 19401 RVA: 0x00018CFE File Offset: 0x00016EFE
		private bool IsFreeStepClaimable(int step)
		{
			return false;
		}

		// Token: 0x06004BCA RID: 19402 RVA: 0x00018D01 File Offset: 0x00016F01
		private bool IsPaidStepClaimable(int step)
		{
			return false;
		}

		// Token: 0x06004BCB RID: 19403 RVA: 0x00018D04 File Offset: 0x00016F04
		public void ClaimFreeStep(int step)
		{
		}

		// Token: 0x06004BCC RID: 19404 RVA: 0x00018D06 File Offset: 0x00016F06
		public void ClaimPaidStep(int step)
		{
		}

		// Token: 0x06004BCD RID: 19405 RVA: 0x00018D08 File Offset: 0x00016F08
		private void MarkAllStepsAsClaimed()
		{
		}

		// Token: 0x06004BCE RID: 19406 RVA: 0x00018D0A File Offset: 0x00016F0A
		public bool IsVaultClaimed()
		{
			return false;
		}

		// Token: 0x06004BCF RID: 19407 RVA: 0x00018D0D File Offset: 0x00016F0D
		public void MarkVaultAsClaimed()
		{
		}

		// Token: 0x06004BD0 RID: 19408 RVA: 0x00018D0F File Offset: 0x00016F0F
		private void GiveStepRewards(MagicPassStepModel stepModel, bool isPaidReward)
		{
		}

		// Token: 0x06004BD1 RID: 19409 RVA: 0x00018D11 File Offset: 0x00016F11
		public bool HasBulkRewardInQueue()
		{
			return false;
		}

		// Token: 0x06004BD2 RID: 19410 RVA: 0x00018D14 File Offset: 0x00016F14
		public Task GiveBulkRewardInQueue()
		{
			return null;
		}

		// Token: 0x06004BD3 RID: 19411 RVA: 0x00018D17 File Offset: 0x00016F17
		public void QueueUnclaimedRewards()
		{
		}

		// Token: 0x06004BD4 RID: 19412 RVA: 0x00018D19 File Offset: 0x00016F19
		public Task GiveUnclaimedRewardsInQueue()
		{
			return null;
		}

		// Token: 0x06004BD5 RID: 19413 RVA: 0x00018D1C File Offset: 0x00016F1C
		public void GiveUnclaimedRewardsDirectly()
		{
		}

		// Token: 0x06004BD6 RID: 19414 RVA: 0x00018D1E File Offset: 0x00016F1E
		private RewardModel GetStepReward(MagicPassStepModel stepModel, bool isPaidReward)
		{
			return null;
		}

		// Token: 0x06004BD7 RID: 19415 RVA: 0x00018D21 File Offset: 0x00016F21
		public List<RewardModel> GetUnclaimedRewards()
		{
			return null;
		}

		// Token: 0x06004BD8 RID: 19416 RVA: 0x00018D24 File Offset: 0x00016F24
		public bool HasAnyUnclaimedRewards()
		{
			return false;
		}

		// Token: 0x06004BD9 RID: 19417 RVA: 0x00018D27 File Offset: 0x00016F27
		public int GetUnclaimedRewardCount()
		{
			return 0;
		}

		// Token: 0x06004BDA RID: 19418 RVA: 0x00018D2A File Offset: 0x00016F2A
		public List<RewardModel> GetMergedUnclaimedRewards()
		{
			return null;
		}

		// Token: 0x06004BDB RID: 19419 RVA: 0x00018D2D File Offset: 0x00016F2D
		private void TryMergeReward(RewardModel reward, List<RewardModel> rewards, Dictionary<CurrencyType, RewardModel> mergedRewards)
		{
		}

		// Token: 0x06004BDC RID: 19420 RVA: 0x00018D2F File Offset: 0x00016F2F
		public bool IsLobbyIconVisible()
		{
			return false;
		}

		// Token: 0x06004BDD RID: 19421 RVA: 0x00018D32 File Offset: 0x00016F32
		public bool IsLobbyIconUnclaimedRewardCountVisible()
		{
			return false;
		}

		// Token: 0x06004BDE RID: 19422 RVA: 0x00018D35 File Offset: 0x00016F35
		public bool ShouldShowCollectibleEarnAnimationOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x06004BDF RID: 19423 RVA: 0x00018D38 File Offset: 0x00016F38
		private bool IsKeyCountIncreased()
		{
			return false;
		}

		// Token: 0x06004BE0 RID: 19424 RVA: 0x00018D3B File Offset: 0x00016F3B
		private bool IsStepIncreased()
		{
			return false;
		}

		// Token: 0x06004BE1 RID: 19425 RVA: 0x00018D3E File Offset: 0x00016F3E
		public bool IsLobbyIconStepIncreased()
		{
			return false;
		}

		// Token: 0x06004BE2 RID: 19426 RVA: 0x00018D41 File Offset: 0x00016F41
		public float GetCurrentLobbyIconProgress()
		{
			return 0f;
		}

		// Token: 0x06004BE3 RID: 19427 RVA: 0x00018D48 File Offset: 0x00016F48
		public float GetLastSeenLobbyButtonProgress()
		{
			return 0f;
		}

		// Token: 0x06004BE4 RID: 19428 RVA: 0x00018D4F File Offset: 0x00016F4F
		public void TrySetLastSeenLobbyButtonProgress()
		{
		}

		// Token: 0x06004BE5 RID: 19429 RVA: 0x00018D51 File Offset: 0x00016F51
		public void TrySetLastSeenProgress()
		{
		}

		// Token: 0x06004BE6 RID: 19430 RVA: 0x00018D53 File Offset: 0x00016F53
		public bool IsEventActive()
		{
			return false;
		}

		// Token: 0x06004BE7 RID: 19431 RVA: 0x00018D56 File Offset: 0x00016F56
		public bool IsTimeUp()
		{
			return false;
		}

		// Token: 0x06004BE8 RID: 19432 RVA: 0x00018D59 File Offset: 0x00016F59
		public bool ShouldShowTutorial()
		{
			return false;
		}

		// Token: 0x06004BE9 RID: 19433 RVA: 0x00018D5C File Offset: 0x00016F5C
		public bool ShouldShowFinishedPopUp()
		{
			return false;
		}

		// Token: 0x06004BEA RID: 19434 RVA: 0x00018D5F File Offset: 0x00016F5F
		public bool ShouldShowVaultRewardPopUp()
		{
			return false;
		}

		// Token: 0x06004BEB RID: 19435 RVA: 0x00018D62 File Offset: 0x00016F62
		public bool ShouldShowOffer()
		{
			return false;
		}

		// Token: 0x06004BEC RID: 19436 RVA: 0x00018D65 File Offset: 0x00016F65
		public bool IsPlayOnActive()
		{
			return false;
		}

		// Token: 0x06004BED RID: 19437 RVA: 0x00018D68 File Offset: 0x00016F68
		public void MarkPlayOnAsUsed()
		{
		}

		// Token: 0x06004BEE RID: 19438 RVA: 0x00018D6A File Offset: 0x00016F6A
		public void MarkEventAsFinished()
		{
		}

		// Token: 0x06004BEF RID: 19439 RVA: 0x00018D6C File Offset: 0x00016F6C
		public void MarkEventAsClaimedLocally()
		{
		}

		// Token: 0x06004BF0 RID: 19440 RVA: 0x00018D6E File Offset: 0x00016F6E
		private void MarkAsClaimedLocally()
		{
		}

		// Token: 0x06004BF1 RID: 19441 RVA: 0x00018D70 File Offset: 0x00016F70
		private void EquipMagicPassProfileFrameAndNameStyle()
		{
		}

		// Token: 0x06004BF2 RID: 19442 RVA: 0x00018D72 File Offset: 0x00016F72
		public void UnequipMagicPassProfileFrameAndNameStyle()
		{
		}

		// Token: 0x06004BF3 RID: 19443 RVA: 0x00018D74 File Offset: 0x00016F74
		public int GetMagicPassMaxLifeAmount()
		{
			return 0;
		}

		// Token: 0x06004BF4 RID: 19444 RVA: 0x00018D77 File Offset: 0x00016F77
		public ProfileFrameInfo GetMagicPassFrameInfo()
		{
			return null;
		}

		// Token: 0x06004BF5 RID: 19445 RVA: 0x00018D7A File Offset: 0x00016F7A
		public ProfileNameStyleInfo GetMagicPassNameStyleInfo()
		{
			return null;
		}

		// Token: 0x06004BF6 RID: 19446 RVA: 0x00018D7D File Offset: 0x00016F7D
		public MagicPassViewModel GetViewModel()
		{
			return null;
		}

		// Token: 0x06004BF7 RID: 19447 RVA: 0x00018D80 File Offset: 0x00016F80
		public int GetTicketClaimReward()
		{
			return 0;
		}

		// Token: 0x06004BF8 RID: 19448 RVA: 0x00018D83 File Offset: 0x00016F83
		public void ClaimedMagicPassTicket(string messageId)
		{
		}

		// Token: 0x06004BF9 RID: 19449 RVA: 0x00018D85 File Offset: 0x00016F85
		public bool IsTicketClaimed(string messageId)
		{
			return false;
		}

		// Token: 0x06004BFA RID: 19450 RVA: 0x00018D88 File Offset: 0x00016F88
		public void ResetClaimedTickets()
		{
		}

		// Token: 0x06004BFB RID: 19451 RVA: 0x00018D8A File Offset: 0x00016F8A
		public bool IsEventEnabled()
		{
			return false;
		}

		// Token: 0x06004BFC RID: 19452 RVA: 0x00018D8D File Offset: 0x00016F8D
		private void TrySetLastCompletedStep()
		{
		}

		// Token: 0x06004BFD RID: 19453 RVA: 0x00018D8F File Offset: 0x00016F8F
		public MagicPassCacheModel GetCacheEventInfo()
		{
			return null;
		}

		// Token: 0x06004BFE RID: 19454 RVA: 0x00018D92 File Offset: 0x00016F92
		public bool IsLobbyShown()
		{
			return false;
		}

		// Token: 0x06004BFF RID: 19455 RVA: 0x00018D95 File Offset: 0x00016F95
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x06004C00 RID: 19456 RVA: 0x00018D98 File Offset: 0x00016F98
		public string GetReadableEventId()
		{
			return null;
		}

		// Token: 0x04002B5E RID: 11102
		private MagicPassDataService _dataService;

		// Token: 0x04002B5F RID: 11103
		private MagicPassStateService _stateService;

		// Token: 0x04002B60 RID: 11104
		private MagicPassRemoteService _remoteService;

		// Token: 0x04002B61 RID: 11105
		private CustomUpdater _customUpdater;

		// Token: 0x04002B62 RID: 11106
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04002B63 RID: 11107
		private IPlayerService _playerService;

		// Token: 0x04002B64 RID: 11108
		private SyncService _syncService;

		// Token: 0x04002B65 RID: 11109
		private IAPService _iapService;

		// Token: 0x04002B66 RID: 11110
		private RewardService _rewardService;

		// Token: 0x04002B67 RID: 11111
		private InventoryService _inventoryService;

		// Token: 0x04002B68 RID: 11112
		private CollectionService _collectionService;

		// Token: 0x04002B69 RID: 11113
		private TeamChatService _teamChatService;

		// Token: 0x04002B6A RID: 11114
		private MagicPassViewModel _viewModel;
	}
}
