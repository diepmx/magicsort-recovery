using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.PawTouchOffer.Scripts
{
	// Token: 0x020007C1 RID: 1985
	public class PawTouchOfferService : IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable
	{
		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x06003F40 RID: 16192 RVA: 0x00014D44 File Offset: 0x00012F44
		public PawTouchOfferConfig Config
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x06003F41 RID: 16193 RVA: 0x00014D47 File Offset: 0x00012F47
		public PawTouchOfferDataService DataService { get; }

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x06003F42 RID: 16194 RVA: 0x00014D4F File Offset: 0x00012F4F
		public PawTouchOfferStateService StateService { get; }

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x06003F43 RID: 16195 RVA: 0x00014D57 File Offset: 0x00012F57
		public PawTouchOfferRemoteService RemoteService { get; }

		// Token: 0x06003F44 RID: 16196 RVA: 0x00014D5F File Offset: 0x00012F5F
		public PawTouchOfferService(PawTouchOfferDataService dataService, PawTouchOfferStateService stateService, PawTouchOfferRemoteService remoteService, CustomUpdater customUpdater, RemoteConfigs remoteConfigs)
		{
		}

		// Token: 0x06003F45 RID: 16197 RVA: 0x00014D67 File Offset: 0x00012F67
		public void Initialize()
		{
		}

		// Token: 0x06003F46 RID: 16198 RVA: 0x00014D69 File Offset: 0x00012F69
		public void Dispose()
		{
		}

		// Token: 0x06003F47 RID: 16199 RVA: 0x00014D6B File Offset: 0x00012F6B
		public void InitializeData()
		{
		}

		// Token: 0x06003F48 RID: 16200 RVA: 0x00014D6D File Offset: 0x00012F6D
		public void IntervalUpdate()
		{
		}

		// Token: 0x06003F49 RID: 16201 RVA: 0x00014D6F File Offset: 0x00012F6F
		private void TryFetchCurrentEvent()
		{
		}

		// Token: 0x06003F4A RID: 16202 RVA: 0x00014D71 File Offset: 0x00012F71
		private Task TrySendGetPawTouchOfferRequest()
		{
			return null;
		}

		// Token: 0x06003F4B RID: 16203 RVA: 0x00014D74 File Offset: 0x00012F74
		private Task TrySendClaimPawTouchOfferRequest()
		{
			return null;
		}

		// Token: 0x06003F4C RID: 16204 RVA: 0x00014D77 File Offset: 0x00012F77
		public int GetRemainingTimeInSeconds()
		{
			return 0;
		}

		// Token: 0x06003F4D RID: 16205 RVA: 0x00029C1C File Offset: 0x00027E1C
		private DateTime GetEndDateTime()
		{
			return default(DateTime);
		}

		// Token: 0x06003F4E RID: 16206 RVA: 0x00014D7A File Offset: 0x00012F7A
		public int GetShowRemainingTimeInSeconds()
		{
			return 0;
		}

		// Token: 0x06003F4F RID: 16207 RVA: 0x00029C34 File Offset: 0x00027E34
		public DateTime GetShowEndDateTime()
		{
			return default(DateTime);
		}

		// Token: 0x06003F50 RID: 16208 RVA: 0x00014D7D File Offset: 0x00012F7D
		public void OnPlayOnContainerShowed(PawTouchOfferPackage offerPackage)
		{
		}

		// Token: 0x06003F51 RID: 16209 RVA: 0x00014D7F File Offset: 0x00012F7F
		public Task<bool> PurchaseOffer(IAPConfigModel iapConfigModel)
		{
			return null;
		}

		// Token: 0x06003F52 RID: 16210 RVA: 0x00014D82 File Offset: 0x00012F82
		public void OnPurchaseOffer(string productId, out List<RewardModel> rewards)
		{
			rewards = null;
		}

		// Token: 0x06003F53 RID: 16211 RVA: 0x00014D87 File Offset: 0x00012F87
		private PawTouchOfferPackage GetOfferPackage(string productId, out bool isFallback)
		{
			isFallback = default(bool);
			return null;
		}

		// Token: 0x06003F54 RID: 16212 RVA: 0x00014D91 File Offset: 0x00012F91
		public Dictionary<string, IAPConfigModel> GetUniqueIAPConfigModels()
		{
			return null;
		}

		// Token: 0x06003F55 RID: 16213 RVA: 0x00014D94 File Offset: 0x00012F94
		[CanBeNull]
		public IAPConfigModel GetIAPConfigModel(string iapProductId)
		{
			return null;
		}

		// Token: 0x04002418 RID: 9240
		private readonly RemoteConfigs _remoteConfigs;

		// Token: 0x04002419 RID: 9241
		private readonly CustomUpdater _customUpdater;
	}
}
