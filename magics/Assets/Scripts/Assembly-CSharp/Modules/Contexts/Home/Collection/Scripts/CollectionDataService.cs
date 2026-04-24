using System;
using System.Collections.Generic;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Collection.Scripts
{
	// Token: 0x02000A78 RID: 2680
	public class CollectionDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x06005AC2 RID: 23234 RVA: 0x0001DC48 File Offset: 0x0001BE48
		public CollectionDataService(ISaveLoad<CollectionModel> saveLoad)
		{
		}

		// Token: 0x06005AC3 RID: 23235 RVA: 0x0001DC50 File Offset: 0x0001BE50
		public void Initialize()
		{
		}

		// Token: 0x06005AC4 RID: 23236 RVA: 0x0001DC52 File Offset: 0x0001BE52
		public void Dispose()
		{
		}

		// Token: 0x06005AC5 RID: 23237 RVA: 0x0001DC54 File Offset: 0x0001BE54
		public void LateUpdate()
		{
		}

		// Token: 0x06005AC6 RID: 23238 RVA: 0x0001DC56 File Offset: 0x0001BE56
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06005AC7 RID: 23239 RVA: 0x0001DC59 File Offset: 0x0001BE59
		public void DataSynced()
		{
		}

		// Token: 0x06005AC8 RID: 23240 RVA: 0x0001DC5B File Offset: 0x0001BE5B
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06005AC9 RID: 23241 RVA: 0x0001DC5E File Offset: 0x0001BE5E
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06005ACA RID: 23242 RVA: 0x0001DC61 File Offset: 0x0001BE61
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06005ACB RID: 23243 RVA: 0x0001DC63 File Offset: 0x0001BE63
		public void DeleteData()
		{
		}

		// Token: 0x06005ACC RID: 23244 RVA: 0x0001DC65 File Offset: 0x0001BE65
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x06005ACD RID: 23245 RVA: 0x0001DC67 File Offset: 0x0001BE67
		public void StartNewEvent(CollectionResponseModel response)
		{
		}

		// Token: 0x06005ACE RID: 23246 RVA: 0x0001DC69 File Offset: 0x0001BE69
		public CollectionCacheModel GetCachedEventInfo()
		{
			return null;
		}

		// Token: 0x06005ACF RID: 23247 RVA: 0x0001DC6C File Offset: 0x0001BE6C
		public bool IsClaimed()
		{
			return false;
		}

		// Token: 0x06005AD0 RID: 23248 RVA: 0x0001DC6F File Offset: 0x0001BE6F
		public void ClaimEvent()
		{
		}

		// Token: 0x06005AD1 RID: 23249 RVA: 0x0001DC71 File Offset: 0x0001BE71
		public bool IsIntroducedInLifeTime()
		{
			return false;
		}

		// Token: 0x06005AD2 RID: 23250 RVA: 0x0001DC74 File Offset: 0x0001BE74
		public void MarkIntroducedInLifeTime()
		{
		}

		// Token: 0x06005AD3 RID: 23251 RVA: 0x0001DC76 File Offset: 0x0001BE76
		public void AddCardToInventory(string cardId)
		{
		}

		// Token: 0x06005AD4 RID: 23252 RVA: 0x0001DC78 File Offset: 0x0001BE78
		public void RemoveCardFromInventory(string cardId, int removeCount = 1)
		{
		}

		// Token: 0x06005AD5 RID: 23253 RVA: 0x0001DC7A File Offset: 0x0001BE7A
		public bool IsCardInInventory(string cardId)
		{
			return false;
		}

		// Token: 0x06005AD6 RID: 23254 RVA: 0x0001DC7D File Offset: 0x0001BE7D
		public bool IsCardNew(string cardId)
		{
			return false;
		}

		// Token: 0x06005AD7 RID: 23255 RVA: 0x0001DC80 File Offset: 0x0001BE80
		public void MarkCardAsSeen(string cardId)
		{
		}

		// Token: 0x06005AD8 RID: 23256 RVA: 0x0001DC82 File Offset: 0x0001BE82
		public CardInventoryDataModel GetCardInventoryData(string cardId)
		{
			return null;
		}

		// Token: 0x06005AD9 RID: 23257 RVA: 0x0001DC85 File Offset: 0x0001BE85
		public List<CardInventoryDataModel> GetCardInventory()
		{
			return null;
		}

		// Token: 0x06005ADA RID: 23258 RVA: 0x0001DC88 File Offset: 0x0001BE88
		public void ResetInventory()
		{
		}

		// Token: 0x06005ADB RID: 23259 RVA: 0x0001DC8A File Offset: 0x0001BE8A
		public void SetNewCardOpeningBoost(int boost)
		{
		}

		// Token: 0x06005ADC RID: 23260 RVA: 0x0001DC8C File Offset: 0x0001BE8C
		public int GetNewCardOpeningBoost()
		{
			return 0;
		}

		// Token: 0x06005ADD RID: 23261 RVA: 0x0001DC8F File Offset: 0x0001BE8F
		public bool IsGoldCollectionActive()
		{
			return false;
		}

		// Token: 0x06005ADE RID: 23262 RVA: 0x0001DC92 File Offset: 0x0001BE92
		public void SetGoldCollectionActive(bool isActive)
		{
		}

		// Token: 0x06005ADF RID: 23263 RVA: 0x0001DC94 File Offset: 0x0001BE94
		public void AddCompletedTheme(string themeId)
		{
		}

		// Token: 0x06005AE0 RID: 23264 RVA: 0x0001DC96 File Offset: 0x0001BE96
		public void RemoveCompletedTheme(string themeId)
		{
		}

		// Token: 0x06005AE1 RID: 23265 RVA: 0x0001DC98 File Offset: 0x0001BE98
		public bool IsThemeCompleted(string themeId)
		{
			return false;
		}

		// Token: 0x06005AE2 RID: 23266 RVA: 0x0001DC9B File Offset: 0x0001BE9B
		public List<string> GetCompletedThemes()
		{
			return null;
		}

		// Token: 0x06005AE3 RID: 23267 RVA: 0x0001DC9E File Offset: 0x0001BE9E
		public bool HasAnyCompletedTheme()
		{
			return false;
		}

		// Token: 0x06005AE4 RID: 23268 RVA: 0x0001DCA1 File Offset: 0x0001BEA1
		public List<CardHelpDataModel> GetSentCards()
		{
			return null;
		}

		// Token: 0x06005AE5 RID: 23269 RVA: 0x0001DCA4 File Offset: 0x0001BEA4
		public List<CardHelpDataModel> GetReceivedCards()
		{
			return null;
		}

		// Token: 0x06005AE6 RID: 23270 RVA: 0x0001DCA7 File Offset: 0x0001BEA7
		public void AddSentCard(CardHelpDataModel cardHelpDataModel)
		{
		}

		// Token: 0x06005AE7 RID: 23271 RVA: 0x0001DCA9 File Offset: 0x0001BEA9
		public void UpdateSentCards(List<CardHelpDataModel> sentCardsLocal)
		{
		}

		// Token: 0x06005AE8 RID: 23272 RVA: 0x0001DCAB File Offset: 0x0001BEAB
		public void UpdateReceivedCards(List<CardHelpDataModel> receivedCardsLocal)
		{
		}

		// Token: 0x06005AE9 RID: 23273 RVA: 0x0001DCAD File Offset: 0x0001BEAD
		public void MarkAllReceivedCardAsClaimed()
		{
		}

		// Token: 0x06005AEA RID: 23274 RVA: 0x0001DCAF File Offset: 0x0001BEAF
		public bool IsClaimedActivationReward()
		{
			return false;
		}

		// Token: 0x06005AEB RID: 23275 RVA: 0x0001DCB2 File Offset: 0x0001BEB2
		public void MarkAsActivationRewardClaimed()
		{
		}

		// Token: 0x06005AEC RID: 23276 RVA: 0x0001DCB4 File Offset: 0x0001BEB4
		public void MarkAsActivationRewardUnclaimed()
		{
		}

		// Token: 0x06005AED RID: 23277 RVA: 0x0001DCB6 File Offset: 0x0001BEB6
		public long GetStartTime()
		{
			return 0L;
		}

		// Token: 0x06005AEE RID: 23278 RVA: 0x0001DCBA File Offset: 0x0001BEBA
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x06005AEF RID: 23279 RVA: 0x0001DCBD File Offset: 0x0001BEBD
		public void ClearCacheForDebug()
		{
		}

		// Token: 0x04003414 RID: 13332
		private CollectionModel _model;

		// Token: 0x04003415 RID: 13333
		private ISaveLoad<CollectionModel> _saveLoad;

		// Token: 0x04003416 RID: 13334
		private bool _isMarkedForLateUpdate;

		// Token: 0x04003417 RID: 13335
		private bool _isDataChangedSinceLastSave;
	}
}
