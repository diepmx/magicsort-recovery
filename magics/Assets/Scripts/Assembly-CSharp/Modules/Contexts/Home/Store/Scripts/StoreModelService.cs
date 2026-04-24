using System;
using System.Collections.Generic;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x0200062E RID: 1582
	public class StoreModelService : IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06002F88 RID: 12168 RVA: 0x0000FB7A File Offset: 0x0000DD7A
		// (set) Token: 0x06002F89 RID: 12169 RVA: 0x0000FB82 File Offset: 0x0000DD82
		public StoreViewService StoreViewService { get; private set; }

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06002F8A RID: 12170 RVA: 0x0000FB8B File Offset: 0x0000DD8B
		private StoreConfigModelV2 StoreConfigModelV2
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06002F8B RID: 12171 RVA: 0x0000FB8E File Offset: 0x0000DD8E
		public bool IsNewStoreEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x06002F8C RID: 12172 RVA: 0x0000FB91 File Offset: 0x0000DD91
		public bool IsSelectiveNoAdsBundleEnabled { get; }

		// Token: 0x06002F8D RID: 12173 RVA: 0x0000FB99 File Offset: 0x0000DD99
		public StoreModelService(ISaveLoad<StoreModel> storeDataModelSaveLoad, RemoteConfigs remoteConfigs)
		{
		}

		// Token: 0x06002F8E RID: 12174 RVA: 0x0000FBA1 File Offset: 0x0000DDA1
		public List<StoreBundleModel> GetCoinBundles()
		{
			return null;
		}

		// Token: 0x06002F8F RID: 12175 RVA: 0x0000FBA4 File Offset: 0x0000DDA4
		public List<StoreSpecialBundleModel> GetSpecialBundles()
		{
			return null;
		}

		// Token: 0x06002F90 RID: 12176 RVA: 0x0000FBA7 File Offset: 0x0000DDA7
		public List<StorePermanentBundleModel> GetPermanentBundles()
		{
			return null;
		}

		// Token: 0x06002F91 RID: 12177 RVA: 0x0000FBAA File Offset: 0x0000DDAA
		public bool TryGetCoinStoreBundle(string productId, out StoreBundleModel storeBundle, out int index)
		{
			storeBundle = null;
			index = 0;
			return false;
		}

		// Token: 0x06002F92 RID: 12178 RVA: 0x0000FBB7 File Offset: 0x0000DDB7
		public bool TryGetSpecialStoreBundle(string productId, out StoreSpecialBundleModel specialBundle)
		{
			specialBundle = null;
			return false;
		}

		// Token: 0x06002F93 RID: 12179 RVA: 0x0000FBBD File Offset: 0x0000DDBD
		public bool TryGetPermanentStoreBundle(string productId, out StorePermanentBundleModel permanentBundle, out int index)
		{
			permanentBundle = null;
			index = 0;
			return false;
		}

		// Token: 0x06002F94 RID: 12180 RVA: 0x0000FBCA File Offset: 0x0000DDCA
		private bool TryGetBundle<T>(List<T> bundles, string productId, out T foundBundle, out int index) where T : StoreBundleModel
		{
			foundBundle = default(T);
			index = 0;
			return false;
		}

		// Token: 0x06002F95 RID: 12181 RVA: 0x0000FBDC File Offset: 0x0000DDDC
		public void SetCurrentOfferRank(int index)
		{
		}

		// Token: 0x06002F96 RID: 12182 RVA: 0x0000FBDE File Offset: 0x0000DDDE
		private int GetCurrentOfferRank()
		{
			return 0;
		}

		// Token: 0x06002F97 RID: 12183 RVA: 0x0000FBE1 File Offset: 0x0000DDE1
		public void SetMaxPurchasedBundleIndex(int index)
		{
		}

		// Token: 0x06002F98 RID: 12184 RVA: 0x0000FBE3 File Offset: 0x0000DDE3
		public int GetMaxPurchasedBundleIndex()
		{
			return 0;
		}

		// Token: 0x06002F99 RID: 12185 RVA: 0x0000FBE6 File Offset: 0x0000DDE6
		public bool TryGetCurrentSpecialOffer(out StoreSpecialBundleModel specialBundle)
		{
			specialBundle = null;
			return false;
		}

		// Token: 0x06002F9A RID: 12186 RVA: 0x0000FBEC File Offset: 0x0000DDEC
		public bool TryGetDailyReward(out StoreDailyRewardModel dailyReward)
		{
			dailyReward = null;
			return false;
		}

		// Token: 0x06002F9B RID: 12187 RVA: 0x0000FBF2 File Offset: 0x0000DDF2
		public bool TryGetMagicPassOffer(out StoreMagicPassOfferModel magicPassOffer)
		{
			magicPassOffer = null;
			return false;
		}

		// Token: 0x06002F9C RID: 12188 RVA: 0x0000FBF8 File Offset: 0x0000DDF8
		public void Initialize()
		{
		}

		// Token: 0x06002F9D RID: 12189 RVA: 0x0000FBFA File Offset: 0x0000DDFA
		public void Dispose()
		{
		}

		// Token: 0x06002F9E RID: 12190 RVA: 0x0000FBFC File Offset: 0x0000DDFC
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x06002F9F RID: 12191 RVA: 0x0000FBFE File Offset: 0x0000DDFE
		public void LateUpdate()
		{
		}

		// Token: 0x06002FA0 RID: 12192 RVA: 0x0000FC00 File Offset: 0x0000DE00
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06002FA1 RID: 12193 RVA: 0x0000FC03 File Offset: 0x0000DE03
		public void DataSynced()
		{
		}

		// Token: 0x06002FA2 RID: 12194 RVA: 0x0000FC05 File Offset: 0x0000DE05
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06002FA3 RID: 12195 RVA: 0x0000FC08 File Offset: 0x0000DE08
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06002FA4 RID: 12196 RVA: 0x0000FC0B File Offset: 0x0000DE0B
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06002FA5 RID: 12197 RVA: 0x0000FC0D File Offset: 0x0000DE0D
		public void DeleteData()
		{
		}

		// Token: 0x04001AD8 RID: 6872
		private readonly ISaveLoad<StoreModel> _storeDataModelSaveLoad;

		// Token: 0x04001AD9 RID: 6873
		private readonly RemoteConfigs _remoteConfigs;

		// Token: 0x04001ADA RID: 6874
		private StoreModel _storeModel;

		// Token: 0x04001ADB RID: 6875
		private bool _isMarkedForLateUpdate;

		// Token: 0x04001ADC RID: 6876
		private bool _isDataChangedSinceLastSave;
	}
}
