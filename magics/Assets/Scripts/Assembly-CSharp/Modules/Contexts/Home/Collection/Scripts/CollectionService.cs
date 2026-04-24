using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.Collection.Scripts.UI;
using Modules.Contexts.Home.MagicLab.Scripts;
using Modules.Contexts.Home.Teams.Scripts.UI;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts
{
	// Token: 0x02000A7F RID: 2687
	public class CollectionService : IRestartableService, IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable, ILateLoginService
	{
		// Token: 0x14000054 RID: 84
		// (add) Token: 0x06005AFC RID: 23292 RVA: 0x0001DCFA File Offset: 0x0001BEFA
		// (remove) Token: 0x06005AFD RID: 23293 RVA: 0x0001DCFC File Offset: 0x0001BEFC
		public event Action OnCardInventoryUpdated
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x06005AFE RID: 23294 RVA: 0x0001DCFE File Offset: 0x0001BEFE
		public CollectionService(CollectionDataService dataService, CollectionStateService stateService, CollectionRemoteService remoteService, RemoteConfigs remoteConfigs, CustomUpdater customUpdater, TeamChatService chatService, TeamsService teamsService, MagicLabService magicLabService)
		{
		}

		// Token: 0x06005AFF RID: 23295 RVA: 0x0001DD06 File Offset: 0x0001BF06
		public void Initialize()
		{
		}

		// Token: 0x06005B00 RID: 23296 RVA: 0x0001DD08 File Offset: 0x0001BF08
		public void InitializeData()
		{
		}

		// Token: 0x06005B01 RID: 23297 RVA: 0x0001DD0A File Offset: 0x0001BF0A
		private void InitializeCollectionDataMaps()
		{
		}

		// Token: 0x06005B02 RID: 23298 RVA: 0x0001DD0C File Offset: 0x0001BF0C
		public void IntervalUpdate()
		{
		}

		// Token: 0x06005B03 RID: 23299 RVA: 0x0001DD0E File Offset: 0x0001BF0E
		private void TryFetchCurrentEvent()
		{
		}

		// Token: 0x06005B04 RID: 23300 RVA: 0x0001DD10 File Offset: 0x0001BF10
		private void FetchCurrentEvent()
		{
		}

		// Token: 0x06005B05 RID: 23301 RVA: 0x0001DD12 File Offset: 0x0001BF12
		private void TryStartNewEvent(CollectionResponseModel response)
		{
		}

		// Token: 0x06005B06 RID: 23302 RVA: 0x0001DD14 File Offset: 0x0001BF14
		private bool ShouldStartNewEvent(CollectionResponseModel response)
		{
			return false;
		}

		// Token: 0x06005B07 RID: 23303 RVA: 0x0001DD17 File Offset: 0x0001BF17
		public void ClaimEvent()
		{
		}

		// Token: 0x06005B08 RID: 23304 RVA: 0x0001DD19 File Offset: 0x0001BF19
		public bool IsEventActive()
		{
			return false;
		}

		// Token: 0x06005B09 RID: 23305 RVA: 0x0001DD1C File Offset: 0x0001BF1C
		public bool IsEligible()
		{
			return false;
		}

		// Token: 0x06005B0A RID: 23306 RVA: 0x0001DD1F File Offset: 0x0001BF1F
		public bool IsEventEnabled()
		{
			return false;
		}

		// Token: 0x06005B0B RID: 23307 RVA: 0x0001DD22 File Offset: 0x0001BF22
		public bool IsNotIntroduced()
		{
			return false;
		}

		// Token: 0x06005B0C RID: 23308 RVA: 0x0001DD25 File Offset: 0x0001BF25
		public bool IsTimeUp()
		{
			return false;
		}

		// Token: 0x06005B0D RID: 23309 RVA: 0x0001DD28 File Offset: 0x0001BF28
		public void MarkEventIntroducedEverInLifeTime()
		{
		}

		// Token: 0x06005B0E RID: 23310 RVA: 0x0001DD2A File Offset: 0x0001BF2A
		public bool GetEventIntroducedEverInLifeTime()
		{
			return false;
		}

		// Token: 0x06005B0F RID: 23311 RVA: 0x0001DD2D File Offset: 0x0001BF2D
		public string GetEventId()
		{
			return null;
		}

		// Token: 0x06005B10 RID: 23312 RVA: 0x0001DD30 File Offset: 0x0001BF30
		public long GetRemainingSeconds()
		{
			return 0L;
		}

		// Token: 0x06005B11 RID: 23313 RVA: 0x0002A5DC File Offset: 0x000287DC
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06005B12 RID: 23314 RVA: 0x0001DD34 File Offset: 0x0001BF34
		public void Dispose()
		{
		}

		// Token: 0x06005B13 RID: 23315 RVA: 0x0001DD36 File Offset: 0x0001BF36
		private CollectionConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x06005B14 RID: 23316 RVA: 0x0001DD39 File Offset: 0x0001BF39
		public int GetCollectionUnlockLevel()
		{
			return 0;
		}

		// Token: 0x06005B15 RID: 23317 RVA: 0x0001DD3C File Offset: 0x0001BF3C
		public void AddCardToInventory(string cardId)
		{
		}

		// Token: 0x06005B16 RID: 23318 RVA: 0x0001DD3E File Offset: 0x0001BF3E
		public void RemoveCardFromInventory(string cardId, int removeCount = 1)
		{
		}

		// Token: 0x06005B17 RID: 23319 RVA: 0x0001DD40 File Offset: 0x0001BF40
		public bool IsCardInInventory(string cardId)
		{
			return false;
		}

		// Token: 0x06005B18 RID: 23320 RVA: 0x0001DD43 File Offset: 0x0001BF43
		public bool IsCardMissing(string cardId)
		{
			return false;
		}

		// Token: 0x06005B19 RID: 23321 RVA: 0x0001DD46 File Offset: 0x0001BF46
		public bool IsCardNew(string cardId)
		{
			return false;
		}

		// Token: 0x06005B1A RID: 23322 RVA: 0x0001DD49 File Offset: 0x0001BF49
		public int GetCardCount(string cardId)
		{
			return 0;
		}

		// Token: 0x06005B1B RID: 23323 RVA: 0x0001DD4C File Offset: 0x0001BF4C
		public int GetDuplicatedCardCount(string cardId)
		{
			return 0;
		}

		// Token: 0x06005B1C RID: 23324 RVA: 0x0001DD4F File Offset: 0x0001BF4F
		public List<CardInventoryDataModel> GetCardInventory()
		{
			return null;
		}

		// Token: 0x06005B1D RID: 23325 RVA: 0x0001DD52 File Offset: 0x0001BF52
		public void ResetInventory()
		{
		}

		// Token: 0x06005B1E RID: 23326 RVA: 0x0001DD54 File Offset: 0x0001BF54
		public int GetExtraStarCount()
		{
			return 0;
		}

		// Token: 0x06005B1F RID: 23327 RVA: 0x0001DD57 File Offset: 0x0001BF57
		public void OpenBonusChest(int chestIndex)
		{
		}

		// Token: 0x06005B20 RID: 23328 RVA: 0x0001DD59 File Offset: 0x0001BF59
		private List<CollectionBonusChestModel> GetBonusChestModels()
		{
			return null;
		}

		// Token: 0x06005B21 RID: 23329 RVA: 0x0001DD5C File Offset: 0x0001BF5C
		public OpenedCardPackData OpenPack(int packId, CurrencyEarnReason source)
		{
			return null;
		}

		// Token: 0x06005B22 RID: 23330 RVA: 0x0001DD5F File Offset: 0x0001BF5F
		private List<string> OpenBasicPack(int packId)
		{
			return null;
		}

		// Token: 0x06005B23 RID: 23331 RVA: 0x0001DD62 File Offset: 0x0001BF62
		private List<string> OpenMiddlePack(int packId)
		{
			return null;
		}

		// Token: 0x06005B24 RID: 23332 RVA: 0x0001DD65 File Offset: 0x0001BF65
		private List<string> OpenPremiumPack(int packId)
		{
			return null;
		}

		// Token: 0x06005B25 RID: 23333 RVA: 0x0001DD68 File Offset: 0x0001BF68
		private void AddOpenedPackCardsToInventory(OpenedCardPackData openedPack, CurrencyEarnReason source)
		{
		}

		// Token: 0x06005B26 RID: 23334 RVA: 0x0001DD6A File Offset: 0x0001BF6A
		private void UpdateNewCardOpeningBoost(OpenedCardPackData openedPack, bool openedNewCard)
		{
		}

		// Token: 0x06005B27 RID: 23335 RVA: 0x0001DD6C File Offset: 0x0001BF6C
		private bool ShouldOpenNewCard(int packId)
		{
			return false;
		}

		// Token: 0x06005B28 RID: 23336 RVA: 0x0001DD6F File Offset: 0x0001BF6F
		private IEnumerable<CollectionCardData> GetAllCards()
		{
			return null;
		}

		// Token: 0x06005B29 RID: 23337 RVA: 0x0001DD72 File Offset: 0x0001BF72
		private List<string> GetAllCardsPool()
		{
			return null;
		}

		// Token: 0x06005B2A RID: 23338 RVA: 0x0001DD75 File Offset: 0x0001BF75
		private List<string> GetMissingCardsPool()
		{
			return null;
		}

		// Token: 0x06005B2B RID: 23339 RVA: 0x0001DD78 File Offset: 0x0001BF78
		private List<string> Get3PlusStarCardsPool()
		{
			return null;
		}

		// Token: 0x06005B2C RID: 23340 RVA: 0x0001DD7B File Offset: 0x0001BF7B
		private List<string> GetCardsPoolByData(IEnumerable<CollectionCardData> cards)
		{
			return null;
		}

		// Token: 0x06005B2D RID: 23341 RVA: 0x0001DD7E File Offset: 0x0001BF7E
		private int GetCardPoolMultiplier(CollectionCardData card)
		{
			return 0;
		}

		// Token: 0x06005B2E RID: 23342 RVA: 0x0001DD81 File Offset: 0x0001BF81
		private string GetRandomCardFromPool(List<string> pool)
		{
			return null;
		}

		// Token: 0x06005B2F RID: 23343 RVA: 0x0001DD84 File Offset: 0x0001BF84
		private List<string> GetRandomCardsFromPool(List<string> pool, int count)
		{
			return null;
		}

		// Token: 0x06005B30 RID: 23344 RVA: 0x0001DD87 File Offset: 0x0001BF87
		public bool IsCollectionCompleted()
		{
			return false;
		}

		// Token: 0x06005B31 RID: 23345 RVA: 0x0001DD8A File Offset: 0x0001BF8A
		public void OnCollectionCompleted()
		{
		}

		// Token: 0x06005B32 RID: 23346 RVA: 0x0001DD8C File Offset: 0x0001BF8C
		private void AddCompletedTheme(CollectionThemeData theme)
		{
		}

		// Token: 0x06005B33 RID: 23347 RVA: 0x0001DD8E File Offset: 0x0001BF8E
		public void RemoveCompletedTheme(string themeId)
		{
		}

		// Token: 0x06005B34 RID: 23348 RVA: 0x0001DD90 File Offset: 0x0001BF90
		public List<string> GetCompletedThemes()
		{
			return null;
		}

		// Token: 0x06005B35 RID: 23349 RVA: 0x0001DD93 File Offset: 0x0001BF93
		public bool HasAnyCompletedTheme()
		{
			return false;
		}

		// Token: 0x06005B36 RID: 23350 RVA: 0x0001DD96 File Offset: 0x0001BF96
		public RewardModel GetThemeReward(string themeId)
		{
			return null;
		}

		// Token: 0x06005B37 RID: 23351 RVA: 0x0001DD99 File Offset: 0x0001BF99
		private void GiveBonusChestReward(CollectionBonusChestModel chest)
		{
		}

		// Token: 0x06005B38 RID: 23352 RVA: 0x0001DD9B File Offset: 0x0001BF9B
		public List<CollectionThemeData> GetThemes()
		{
			return null;
		}

		// Token: 0x06005B39 RID: 23353 RVA: 0x0001DD9E File Offset: 0x0001BF9E
		public CollectionThemeData GetThemeData(string themeId)
		{
			return null;
		}

		// Token: 0x06005B3A RID: 23354 RVA: 0x0001DDA1 File Offset: 0x0001BFA1
		private bool IsThemeCompleted(CollectionThemeData themeData)
		{
			return false;
		}

		// Token: 0x06005B3B RID: 23355 RVA: 0x0001DDA4 File Offset: 0x0001BFA4
		public int GetThemeProgress(CollectionThemeData theme)
		{
			return 0;
		}

		// Token: 0x06005B3C RID: 23356 RVA: 0x0001DDA7 File Offset: 0x0001BFA7
		public int GetThemeNewCardCount(CollectionThemeData theme)
		{
			return 0;
		}

		// Token: 0x06005B3D RID: 23357 RVA: 0x0001DDAA File Offset: 0x0001BFAA
		public CollectionThemeData GetCardTheme(string cardId)
		{
			return null;
		}

		// Token: 0x06005B3E RID: 23358 RVA: 0x0001DDAD File Offset: 0x0001BFAD
		public CollectionCardData GetCardData(string cardId)
		{
			return null;
		}

		// Token: 0x06005B3F RID: 23359 RVA: 0x0001DDB0 File Offset: 0x0001BFB0
		public int GetCardStarCount(string cardId)
		{
			return 0;
		}

		// Token: 0x06005B40 RID: 23360 RVA: 0x0001DDB3 File Offset: 0x0001BFB3
		public int GetTotalCardProgress()
		{
			return 0;
		}

		// Token: 0x06005B41 RID: 23361 RVA: 0x0001DDB6 File Offset: 0x0001BFB6
		public int GetTotalCardCountInInventory()
		{
			return 0;
		}

		// Token: 0x06005B42 RID: 23362 RVA: 0x0001DDB9 File Offset: 0x0001BFB9
		public int GetTotalCardCount()
		{
			return 0;
		}

		// Token: 0x06005B43 RID: 23363 RVA: 0x0001DDBC File Offset: 0x0001BFBC
		public int GetPackCardCount(int packId)
		{
			return 0;
		}

		// Token: 0x06005B44 RID: 23364 RVA: 0x0001DDBF File Offset: 0x0001BFBF
		public bool IsGoldCollectionActive()
		{
			return false;
		}

		// Token: 0x06005B45 RID: 23365 RVA: 0x0001DDC2 File Offset: 0x0001BFC2
		public void SetGoldCollectionActive(bool isActive)
		{
		}

		// Token: 0x06005B46 RID: 23366 RVA: 0x0001DDC4 File Offset: 0x0001BFC4
		public CollectionViewModel GetViewModel()
		{
			return null;
		}

		// Token: 0x06005B47 RID: 23367 RVA: 0x0001DDC7 File Offset: 0x0001BFC7
		private void CreateViewModel()
		{
		}

		// Token: 0x06005B48 RID: 23368 RVA: 0x0001DDC9 File Offset: 0x0001BFC9
		private void UpdateDynamicViewModelInfos()
		{
		}

		// Token: 0x06005B49 RID: 23369 RVA: 0x0001DDCB File Offset: 0x0001BFCB
		public void MarkThemeCardsAsSeen(CollectionThemeData theme)
		{
		}

		// Token: 0x06005B4A RID: 23370 RVA: 0x0001DDCD File Offset: 0x0001BFCD
		public int GetDailyCardSendLimit()
		{
			return 0;
		}

		// Token: 0x06005B4B RID: 23371 RVA: 0x0001DDD0 File Offset: 0x0001BFD0
		public int GetRemainedDailyCardSendCount()
		{
			return 0;
		}

		// Token: 0x06005B4C RID: 23372 RVA: 0x0001DDD3 File Offset: 0x0001BFD3
		private int GetDailyCardSendCount()
		{
			return 0;
		}

		// Token: 0x06005B4D RID: 23373 RVA: 0x0001DDD6 File Offset: 0x0001BFD6
		public void SendCard(string cardId)
		{
		}

		// Token: 0x06005B4E RID: 23374 RVA: 0x0001DDD8 File Offset: 0x0001BFD8
		public int GetDailyCardRequestLimit()
		{
			return 0;
		}

		// Token: 0x06005B4F RID: 23375 RVA: 0x0001DDDB File Offset: 0x0001BFDB
		public int GetRemainedDailyCardRequestCount()
		{
			return 0;
		}

		// Token: 0x06005B50 RID: 23376 RVA: 0x0001DDDE File Offset: 0x0001BFDE
		public bool RequestCard(string cardId)
		{
			return false;
		}

		// Token: 0x06005B51 RID: 23377 RVA: 0x0002A5F4 File Offset: 0x000287F4
		public CardSendRequestState GetCardSendRequestState(CollectionCardData cardData)
		{
			return CardSendRequestState.SendActive;
		}

		// Token: 0x06005B52 RID: 23378 RVA: 0x0001DDE1 File Offset: 0x0001BFE1
		public string GetActiveCollectionName()
		{
			return null;
		}

		// Token: 0x06005B53 RID: 23379 RVA: 0x0001DDE4 File Offset: 0x0001BFE4
		public string GetActiveCollectionTokenName()
		{
			return null;
		}

		// Token: 0x06005B54 RID: 23380 RVA: 0x0001DDE7 File Offset: 0x0001BFE7
		public string GetActiveCollectionTokenId()
		{
			return null;
		}

		// Token: 0x06005B55 RID: 23381 RVA: 0x0001DDEA File Offset: 0x0001BFEA
		public RewardModel GetActiveCollectionReward()
		{
			return null;
		}

		// Token: 0x06005B56 RID: 23382 RVA: 0x0001DDED File Offset: 0x0001BFED
		public RewardModel GetActiveCollectionRewardWithToken()
		{
			return null;
		}

		// Token: 0x06005B57 RID: 23383 RVA: 0x0001DDF0 File Offset: 0x0001BFF0
		private RewardModel GetActiveTokenReward()
		{
			return null;
		}

		// Token: 0x06005B58 RID: 23384 RVA: 0x0001DDF3 File Offset: 0x0001BFF3
		public void AddCollectionTokenToPlayerData()
		{
		}

		// Token: 0x06005B59 RID: 23385 RVA: 0x0001DDF5 File Offset: 0x0001BFF5
		public void EquipCollectionToken(string tokenId)
		{
		}

		// Token: 0x06005B5A RID: 23386 RVA: 0x0001DDF7 File Offset: 0x0001BFF7
		private void TryLoadCollectionBundleAssets()
		{
		}

		// Token: 0x06005B5B RID: 23387 RVA: 0x0001DDF9 File Offset: 0x0001BFF9
		private void TryLoadCollectionThemeIconsBundle()
		{
		}

		// Token: 0x06005B5C RID: 23388 RVA: 0x0001DDFB File Offset: 0x0001BFFB
		private void TryLoadCollectionCardIconsBundles()
		{
		}

		// Token: 0x06005B5D RID: 23389 RVA: 0x0001DDFD File Offset: 0x0001BFFD
		private bool IsCollectionAssetsDownloadedAndLoaded(string bundleName)
		{
			return false;
		}

		// Token: 0x06005B5E RID: 23390 RVA: 0x0001DE00 File Offset: 0x0001C000
		private void DownloadAndLoadCollectionAssets(string bundleName, int priority = 0)
		{
		}

		// Token: 0x06005B5F RID: 23391 RVA: 0x0001DE02 File Offset: 0x0001C002
		private bool IsPlayerLevelEnoughForBundleDownload()
		{
			return false;
		}

		// Token: 0x06005B60 RID: 23392 RVA: 0x0001DE05 File Offset: 0x0001C005
		private void ApplyPendingCollectionPacks()
		{
		}

		// Token: 0x06005B61 RID: 23393 RVA: 0x0001DE07 File Offset: 0x0001C007
		public List<TeamsAskCardThemeViewModel> GetMissingCards()
		{
			return null;
		}

		// Token: 0x06005B62 RID: 23394 RVA: 0x0001DE0A File Offset: 0x0001C00A
		public bool CanSendCard(string cardId)
		{
			return false;
		}

		// Token: 0x06005B63 RID: 23395 RVA: 0x0001DE0D File Offset: 0x0001C00D
		private void SyncInventoryWithBackend()
		{
		}

		// Token: 0x06005B64 RID: 23396 RVA: 0x0001DE0F File Offset: 0x0001C00F
		private void CompareAndSyncSentCards(List<CardHelpDataModel> sentCardsLocal, List<TeamCardHelpResponse> sentCardsBackend)
		{
		}

		// Token: 0x06005B65 RID: 23397 RVA: 0x0001DE11 File Offset: 0x0001C011
		private void CompareAndSyncReceivedCards(List<CardHelpDataModel> receivedCardsLocal, List<TeamCardHelpResponse> receivedCardsBackend)
		{
		}

		// Token: 0x06005B66 RID: 23398 RVA: 0x0001DE13 File Offset: 0x0001C013
		private void OnCardSent(string messageId, string cardId)
		{
		}

		// Token: 0x06005B67 RID: 23399 RVA: 0x0001DE15 File Offset: 0x0001C015
		public List<CardHelpDataModel> GetNotClaimedReceivedCards()
		{
			return null;
		}

		// Token: 0x06005B68 RID: 23400 RVA: 0x0001DE18 File Offset: 0x0001C018
		public void MarkAllReceivedCardsAsClaimed()
		{
		}

		// Token: 0x06005B69 RID: 23401 RVA: 0x0001DE1A File Offset: 0x0001C01A
		public bool ShouldShowCardReceivedPopUp()
		{
			return false;
		}

		// Token: 0x06005B6A RID: 23402 RVA: 0x0001DE1D File Offset: 0x0001C01D
		public bool ShouldShowThemeCompletedPopup()
		{
			return false;
		}

		// Token: 0x06005B6B RID: 23403 RVA: 0x0001DE20 File Offset: 0x0001C020
		public bool ShouldShowCollectionActivationPopUp()
		{
			return false;
		}

		// Token: 0x06005B6C RID: 23404 RVA: 0x0001DE23 File Offset: 0x0001C023
		public void MarkAsActivationRewardClaimed()
		{
		}

		// Token: 0x06005B6D RID: 23405 RVA: 0x0001DE25 File Offset: 0x0001C025
		public List<RewardModel> GetCollectionActivatedReward()
		{
			return null;
		}

		// Token: 0x06005B6E RID: 23406 RVA: 0x0001DE28 File Offset: 0x0001C028
		private string GetLocalCollectionId()
		{
			return null;
		}

		// Token: 0x06005B6F RID: 23407 RVA: 0x0001DE2B File Offset: 0x0001C02B
		public bool IsNextCollectionStarted()
		{
			return false;
		}

		// Token: 0x06005B70 RID: 23408 RVA: 0x0001DE2E File Offset: 0x0001C02E
		public string GetLocalizedCardName(string cardId)
		{
			return null;
		}

		// Token: 0x06005B71 RID: 23409 RVA: 0x0001DE31 File Offset: 0x0001C031
		public string GetLocalizedThemeName(string themeId)
		{
			return null;
		}

		// Token: 0x06005B72 RID: 23410 RVA: 0x0001DE34 File Offset: 0x0001C034
		public string GetLocalizedActiveCollectionName()
		{
			return null;
		}

		// Token: 0x06005B73 RID: 23411 RVA: 0x0001DE37 File Offset: 0x0001C037
		public string GetLocalizedActiveTokenName()
		{
			return null;
		}

		// Token: 0x06005B74 RID: 23412 RVA: 0x0001DE3A File Offset: 0x0001C03A
		public long GetStartTime()
		{
			return 0L;
		}

		// Token: 0x06005B75 RID: 23413 RVA: 0x0001DE3E File Offset: 0x0001C03E
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x06005B76 RID: 23414 RVA: 0x0001DE41 File Offset: 0x0001C041
		public int GetCompletedThemeCount()
		{
			return 0;
		}

		// Token: 0x06005B77 RID: 23415 RVA: 0x0001DE44 File Offset: 0x0001C044
		public bool IsTeamChatCardRequestActive()
		{
			return false;
		}

		// Token: 0x06005B78 RID: 23416 RVA: 0x0001DE47 File Offset: 0x0001C047
		public bool IsCollectionActiveForTeam()
		{
			return false;
		}

		// Token: 0x06005B79 RID: 23417 RVA: 0x0001DE4A File Offset: 0x0001C04A
		public void ResetCollectionForDebug()
		{
		}

		// Token: 0x0400342C RID: 13356
		private CollectionDataService _dataService;

		// Token: 0x0400342D RID: 13357
		private CollectionStateService _stateService;

		// Token: 0x0400342E RID: 13358
		private CollectionRemoteService _remoteService;

		// Token: 0x0400342F RID: 13359
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04003430 RID: 13360
		private CustomUpdater _customUpdater;

		// Token: 0x04003431 RID: 13361
		private TeamsService _teamsService;

		// Token: 0x04003432 RID: 13362
		private TeamChatService _chatService;

		// Token: 0x04003433 RID: 13363
		private CollectionData _collectionData;

		// Token: 0x04003434 RID: 13364
		private Dictionary<string, CollectionCardData> _cardIdDataMap;

		// Token: 0x04003435 RID: 13365
		private Dictionary<string, CollectionThemeData> _cardIdThemeMap;

		// Token: 0x04003436 RID: 13366
		private Dictionary<(int starCount, bool isGold), int> _cardPoolMultiplierMap;

		// Token: 0x04003437 RID: 13367
		private Dictionary<int, int> _packIdCardCountMap;

		// Token: 0x04003438 RID: 13368
		private CollectionViewModel _viewModel;

		// Token: 0x04003439 RID: 13369
		private GameObject _loadedThemeIconsBundle;

		// Token: 0x0400343A RID: 13370
		private GameObject[] _loadedCardIconBundles;

		// Token: 0x0400343B RID: 13371
		private Dictionary<string, Sprite> _loadedThemeIcons;

		// Token: 0x0400343C RID: 13372
		private Dictionary<string, Sprite> _loadedCardIcons;

		// Token: 0x0400343D RID: 13373
		private List<TeamCardHelpResponse> _receivedCards;

		// Token: 0x0400343E RID: 13374
		private string _backendCollectionId;

		// Token: 0x0400343F RID: 13375
		private readonly MagicLabService _magicLabService;
	}
}
