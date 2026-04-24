using System;
using Modules.Contexts.Application.Notification.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.Application.TrackingSystems.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Application.Inventory.Scripts
{
	// Token: 0x02000BAF RID: 2991
	public class InventoryService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IInitializeForNewDownload, IDataInitializable, IDeletable
	{
		// Token: 0x17001329 RID: 4905
		// (get) Token: 0x060066A8 RID: 26280 RVA: 0x00021304 File Offset: 0x0001F504
		// (set) Token: 0x060066A9 RID: 26281 RVA: 0x0002130C File Offset: 0x0001F50C
		private InventoryModel _playerInventoryModel { get; set; }

		// Token: 0x060066AA RID: 26282 RVA: 0x00021315 File Offset: 0x0001F515
		public InventoryService(ISaveLoad<InventoryModel> saveLoad, RemoteConfigs remoteConfigs, NotificationService notificationService, ApplovinStatSender applovinStatSender)
		{
		}

		// Token: 0x060066AB RID: 26283 RVA: 0x0002131D File Offset: 0x0001F51D
		public void Initialize()
		{
		}

		// Token: 0x060066AC RID: 26284 RVA: 0x0002131F File Offset: 0x0001F51F
		public void InitializeData()
		{
		}

		// Token: 0x060066AD RID: 26285 RVA: 0x00021321 File Offset: 0x0001F521
		public void InitializeForNewDownload()
		{
		}

		// Token: 0x060066AE RID: 26286 RVA: 0x00021323 File Offset: 0x0001F523
		private void GiveFourthBoosterIfEnabled(int amount)
		{
		}

		// Token: 0x060066AF RID: 26287 RVA: 0x00021325 File Offset: 0x0001F525
		public void ApplyAllPending()
		{
		}

		// Token: 0x060066B0 RID: 26288 RVA: 0x00021327 File Offset: 0x0001F527
		public int GetSecondsToFillOneLife()
		{
			return 0;
		}

		// Token: 0x060066B1 RID: 26289 RVA: 0x0002132A File Offset: 0x0001F52A
		public int GetVisibleCurrencyAmountByType(CurrencyType currencyType)
		{
			return 0;
		}

		// Token: 0x060066B2 RID: 26290 RVA: 0x0002132D File Offset: 0x0001F52D
		public int GetCurrencyAmountByTypeIncludingPending(CurrencyType currencyType)
		{
			return 0;
		}

		// Token: 0x060066B3 RID: 26291 RVA: 0x0002AAEC File Offset: 0x00028CEC
		public DateTime GetVisibleLimitlessCurrencyEndDateByType(CurrencyType currencyType)
		{
			return default(DateTime);
		}

		// Token: 0x060066B4 RID: 26292 RVA: 0x0002AB04 File Offset: 0x00028D04
		public DateTime GetVisibleTimedCurrencyEndDateByType(CurrencyType currencyType)
		{
			return default(DateTime);
		}

		// Token: 0x060066B5 RID: 26293 RVA: 0x0002AB1C File Offset: 0x00028D1C
		public DateTime GetLimitlessCurrencyEndDateByTypeIncludingPending(CurrencyType currencyType)
		{
			return default(DateTime);
		}

		// Token: 0x060066B6 RID: 26294 RVA: 0x0002AB34 File Offset: 0x00028D34
		public DateTime GetTimedCurrencyEndDateByTypeIncludingPending(CurrencyType currencyType)
		{
			return default(DateTime);
		}

		// Token: 0x060066B7 RID: 26295 RVA: 0x00021330 File Offset: 0x0001F530
		public void ResetLimitlessCurrencyEndDateByType(CurrencyType currencyType)
		{
		}

		// Token: 0x060066B8 RID: 26296 RVA: 0x00021332 File Offset: 0x0001F532
		public void ResetTimedCurrencyEndDateByType(CurrencyType currencyType)
		{
		}

		// Token: 0x060066B9 RID: 26297 RVA: 0x00021334 File Offset: 0x0001F534
		public bool DoesEnoughVisibleCurrency(CurrencyType currencyType, int amount)
		{
			return false;
		}

		// Token: 0x060066BA RID: 26298 RVA: 0x00021337 File Offset: 0x0001F537
		public void Spend(CurrencySpendReason currencySpendReason, CurrencyType currencyType, int amount)
		{
		}

		// Token: 0x060066BB RID: 26299 RVA: 0x00021339 File Offset: 0x0001F539
		public void UpdateLifeFilledNotification()
		{
		}

		// Token: 0x060066BC RID: 26300 RVA: 0x0002133B File Offset: 0x0001F53B
		public void Earn(CurrencyType currencyType, int amount)
		{
		}

		// Token: 0x060066BD RID: 26301 RVA: 0x0002133D File Offset: 0x0001F53D
		public void Earn(CurrencyType currencyType, TimeSpan timeSpan)
		{
		}

		// Token: 0x060066BE RID: 26302 RVA: 0x0002133F File Offset: 0x0001F53F
		private void EarnLimitless(CurrencyType currencyType, TimeSpan timeSpan)
		{
		}

		// Token: 0x060066BF RID: 26303 RVA: 0x00021341 File Offset: 0x0001F541
		private void EarnTimed(CurrencyType currencyType, TimeSpan timeSpan)
		{
		}

		// Token: 0x060066C0 RID: 26304 RVA: 0x00021343 File Offset: 0x0001F543
		public bool HasVisibleLimitlessCurrencyByType(CurrencyType currencyModelType)
		{
			return false;
		}

		// Token: 0x060066C1 RID: 26305 RVA: 0x00021346 File Offset: 0x0001F546
		public bool HasVisibleTimedCurrencyByType(CurrencyType currencyModelType)
		{
			return false;
		}

		// Token: 0x060066C2 RID: 26306 RVA: 0x00021349 File Offset: 0x0001F549
		private bool CanHasLimitlessCurrencyByType(CurrencyType currencyModelType)
		{
			return false;
		}

		// Token: 0x060066C3 RID: 26307 RVA: 0x0002134C File Offset: 0x0001F54C
		private bool CanHasTimedCurrencyByType(CurrencyType currencyModelType)
		{
			return false;
		}

		// Token: 0x060066C4 RID: 26308 RVA: 0x0002134F File Offset: 0x0001F54F
		public bool HasLimitlessCurrencyByTypeIncludingPending(CurrencyType currencyModelType)
		{
			return false;
		}

		// Token: 0x060066C5 RID: 26309 RVA: 0x00021352 File Offset: 0x0001F552
		public void Pending(CurrencyType currencyType, int amount)
		{
		}

		// Token: 0x060066C6 RID: 26310 RVA: 0x00021354 File Offset: 0x0001F554
		public void Pending(CurrencyType currencyType, TimeSpan timeSpan)
		{
		}

		// Token: 0x060066C7 RID: 26311 RVA: 0x00021356 File Offset: 0x0001F556
		private void PendingLimitless(CurrencyType currencyType, TimeSpan timeSpan)
		{
		}

		// Token: 0x060066C8 RID: 26312 RVA: 0x00021358 File Offset: 0x0001F558
		private void PendingTimed(CurrencyType currencyType, TimeSpan timeSpan)
		{
		}

		// Token: 0x060066C9 RID: 26313 RVA: 0x0002135A File Offset: 0x0001F55A
		public void ApplyPending(CurrencyType currencyType, int amount)
		{
		}

		// Token: 0x060066CA RID: 26314 RVA: 0x0002135C File Offset: 0x0001F55C
		public void ApplyPending(CurrencyType currencyType, TimeSpan timeSpan)
		{
		}

		// Token: 0x060066CB RID: 26315 RVA: 0x0002AB4C File Offset: 0x00028D4C
		private TimeSpan GetPendingLimitlessCurrencyByType(CurrencyType currencyType)
		{
			return default(TimeSpan);
		}

		// Token: 0x060066CC RID: 26316 RVA: 0x0002AB64 File Offset: 0x00028D64
		private TimeSpan GetPendingTimedCurrencyByType(CurrencyType currencyType)
		{
			return default(TimeSpan);
		}

		// Token: 0x060066CD RID: 26317 RVA: 0x0002135E File Offset: 0x0001F55E
		private int GetPendingCurrencyAmountByType(CurrencyType currencyType)
		{
			return 0;
		}

		// Token: 0x060066CE RID: 26318 RVA: 0x00021361 File Offset: 0x0001F561
		public void PendingCollectionPack(int packType, int amount)
		{
		}

		// Token: 0x060066CF RID: 26319 RVA: 0x00021363 File Offset: 0x0001F563
		public void ApplyPendingCollectionPack(int packType, int amount)
		{
		}

		// Token: 0x060066D0 RID: 26320 RVA: 0x00021365 File Offset: 0x0001F565
		public int GetPendingCollectionPack(int packType)
		{
			return 0;
		}

		// Token: 0x060066D1 RID: 26321 RVA: 0x00021368 File Offset: 0x0001F568
		private long GetTimeStamp()
		{
			return 0L;
		}

		// Token: 0x060066D2 RID: 26322 RVA: 0x0002136C File Offset: 0x0001F56C
		public void Dispose()
		{
		}

		// Token: 0x060066D3 RID: 26323 RVA: 0x0002136E File Offset: 0x0001F56E
		public void LateUpdate()
		{
		}

		// Token: 0x060066D4 RID: 26324 RVA: 0x00021370 File Offset: 0x0001F570
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x060066D5 RID: 26325 RVA: 0x00021372 File Offset: 0x0001F572
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x060066D6 RID: 26326 RVA: 0x00021375 File Offset: 0x0001F575
		public void DataSynced()
		{
		}

		// Token: 0x060066D7 RID: 26327 RVA: 0x00021377 File Offset: 0x0001F577
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x060066D8 RID: 26328 RVA: 0x0002137A File Offset: 0x0001F57A
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x060066D9 RID: 26329 RVA: 0x0002137D File Offset: 0x0001F57D
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x060066DA RID: 26330 RVA: 0x0002137F File Offset: 0x0001F57F
		public void DeleteData()
		{
		}

		// Token: 0x060066DB RID: 26331 RVA: 0x00021381 File Offset: 0x0001F581
		public bool HasFreePlayOn()
		{
			return false;
		}

		// Token: 0x060066DC RID: 26332 RVA: 0x00021384 File Offset: 0x0001F584
		public void UseFreePlayOn()
		{
		}

		// Token: 0x060066DD RID: 26333 RVA: 0x00021386 File Offset: 0x0001F586
		public int GetMaxLifeAmount()
		{
			return 0;
		}

		// Token: 0x060066DE RID: 26334 RVA: 0x00021389 File Offset: 0x0001F589
		private bool IsMagicPassActive()
		{
			return false;
		}

		// Token: 0x060066DF RID: 26335 RVA: 0x0002138C File Offset: 0x0001F58C
		private bool IsMagicPassPlayOnActive()
		{
			return false;
		}

		// Token: 0x060066E0 RID: 26336 RVA: 0x0002138F File Offset: 0x0001F58F
		private void SetMagicPassPlayOnAsUsed()
		{
		}

		// Token: 0x060066E1 RID: 26337 RVA: 0x00021391 File Offset: 0x0001F591
		private int GetMagicPassMaxLifeAmount()
		{
			return 0;
		}

		// Token: 0x060066E2 RID: 26338 RVA: 0x00021394 File Offset: 0x0001F594
		private void CheckCanSendEventForSpendCoin(int amount)
		{
		}

		// Token: 0x04003BD8 RID: 15320
		private ISaveLoad<InventoryModel> _saveLoad;

		// Token: 0x04003BDA RID: 15322
		private bool _isMarkedForLateUpdate;

		// Token: 0x04003BDB RID: 15323
		private bool _isDataChangedSinceLastSave;

		// Token: 0x04003BDC RID: 15324
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04003BDD RID: 15325
		private GameEconomyModel _gameEconomyModel;

		// Token: 0x04003BDE RID: 15326
		private NotificationService _notificationService;

		// Token: 0x04003BDF RID: 15327
		private ApplovinStatSender _applovinStatSender;
	}
}
