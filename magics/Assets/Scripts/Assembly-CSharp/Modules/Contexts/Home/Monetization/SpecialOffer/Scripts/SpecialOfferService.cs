using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController;
using Modules.Infrastructure.AssetManagement;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts
{
	// Token: 0x020007CD RID: 1997
	public class SpecialOfferService : IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable, ILobbyShownService
	{
		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x06003FB9 RID: 16313 RVA: 0x00014FA4 File Offset: 0x000131A4
		public SpecialOfferDataService DataService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x06003FBA RID: 16314 RVA: 0x00014FA7 File Offset: 0x000131A7
		public SpecialOfferStateService StateService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06003FBB RID: 16315 RVA: 0x00014FAA File Offset: 0x000131AA
		public SpecialOfferService(CustomUpdater customUpdater, SpecialOfferDataService dataService, SpecialOfferStateService stateService, SpecialOfferRemoteService remoteService, RemoteConfigs remoteConfigs, RewardService rewardService, LobbyEventsService lobbyEventsService, AssetManager assetManager)
		{
		}

		// Token: 0x06003FBC RID: 16316 RVA: 0x00014FB2 File Offset: 0x000131B2
		public void Initialize()
		{
		}

		// Token: 0x06003FBD RID: 16317 RVA: 0x00014FB4 File Offset: 0x000131B4
		public void Dispose()
		{
		}

		// Token: 0x06003FBE RID: 16318 RVA: 0x00014FB6 File Offset: 0x000131B6
		public void IntervalUpdate()
		{
		}

		// Token: 0x06003FBF RID: 16319 RVA: 0x00014FB8 File Offset: 0x000131B8
		public void InitializeData()
		{
		}

		// Token: 0x06003FC0 RID: 16320 RVA: 0x00014FBA File Offset: 0x000131BA
		public void OnPopupOpened()
		{
		}

		// Token: 0x06003FC1 RID: 16321 RVA: 0x00014FBC File Offset: 0x000131BC
		public void TryFetchCurrentEvent()
		{
		}

		// Token: 0x06003FC2 RID: 16322 RVA: 0x00014FBE File Offset: 0x000131BE
		private SpecialOfferRequestModel GetRequestModel()
		{
			return null;
		}

		// Token: 0x06003FC3 RID: 16323 RVA: 0x00014FC1 File Offset: 0x000131C1
		private void HandleSpecialOfferResponse(ApiResponse<SpecialOfferResponse> response)
		{
		}

		// Token: 0x06003FC4 RID: 16324 RVA: 0x00014FC3 File Offset: 0x000131C3
		private void UpdateAndCacheBackendOfferResponse(ApiResponse<SpecialOfferResponse> response)
		{
		}

		// Token: 0x06003FC5 RID: 16325 RVA: 0x00014FC5 File Offset: 0x000131C5
		private void ClearSpecialOfferData()
		{
		}

		// Token: 0x06003FC6 RID: 16326 RVA: 0x00014FC7 File Offset: 0x000131C7
		private Task CheckAndResolveAssetDependencies()
		{
			return null;
		}

		// Token: 0x06003FC7 RID: 16327 RVA: 0x00014FCA File Offset: 0x000131CA
		private void ScheduleSpecialOfferFetch()
		{
		}

		// Token: 0x06003FC8 RID: 16328 RVA: 0x00029C7C File Offset: 0x00027E7C
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06003FC9 RID: 16329 RVA: 0x00014FCC File Offset: 0x000131CC
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x06003FCA RID: 16330 RVA: 0x00014FCF File Offset: 0x000131CF
		public int GetSpecialOfferPopupType()
		{
			return 0;
		}

		// Token: 0x06003FCB RID: 16331 RVA: 0x00014FD2 File Offset: 0x000131D2
		public Dictionary<string, IAPConfigModel> GetSpecialOfferUniqueIAPs()
		{
			return null;
		}

		// Token: 0x06003FCC RID: 16332 RVA: 0x00014FD5 File Offset: 0x000131D5
		public void ClaimPurchasedSpecialOfferRewards(string productId, bool giveRewardsWithoutAnimation)
		{
		}

		// Token: 0x06003FCD RID: 16333 RVA: 0x00014FD7 File Offset: 0x000131D7
		private List<RewardModel> GetRewardsForProductId(string productId)
		{
			return null;
		}

		// Token: 0x06003FCE RID: 16334 RVA: 0x00014FDA File Offset: 0x000131DA
		[CanBeNull]
		public IAPConfigModel GetIAPConfigModel(string iapProductId)
		{
			return null;
		}

		// Token: 0x06003FCF RID: 16335 RVA: 0x00014FDD File Offset: 0x000131DD
		public bool ShouldDisplaySpecialOfferBeforeStore()
		{
			return false;
		}

		// Token: 0x06003FD0 RID: 16336 RVA: 0x00014FE0 File Offset: 0x000131E0
		public bool ShouldForceShowPopup()
		{
			return false;
		}

		// Token: 0x06003FD1 RID: 16337 RVA: 0x00014FE3 File Offset: 0x000131E3
		public string GetOfferName()
		{
			return null;
		}

		// Token: 0x06003FD2 RID: 16338 RVA: 0x00014FE6 File Offset: 0x000131E6
		public string GetEventId()
		{
			return null;
		}

		// Token: 0x06003FD3 RID: 16339 RVA: 0x00014FE9 File Offset: 0x000131E9
		public int GetPopupId()
		{
			return 0;
		}

		// Token: 0x06003FD4 RID: 16340 RVA: 0x00014FEC File Offset: 0x000131EC
		public bool IsLobbyShown()
		{
			return false;
		}

		// Token: 0x06003FD5 RID: 16341 RVA: 0x00014FEF File Offset: 0x000131EF
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x06003FD6 RID: 16342 RVA: 0x00029C94 File Offset: 0x00027E94
		public SpecialOfferThemeTpye GetThemeType()
		{
			return SpecialOfferThemeTpye.Default;
		}

		// Token: 0x06003FD7 RID: 16343 RVA: 0x00014FF2 File Offset: 0x000131F2
		public bool NeedToDownloadAssets()
		{
			return false;
		}

		// Token: 0x04002453 RID: 9299
		private SpecialOfferDataService _dataService;

		// Token: 0x04002454 RID: 9300
		private SpecialOfferStateService _stateService;

		// Token: 0x04002455 RID: 9301
		private SpecialOfferRemoteService _remoteService;

		// Token: 0x04002456 RID: 9302
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04002457 RID: 9303
		private RewardService _rewardService;

		// Token: 0x04002458 RID: 9304
		private CustomUpdater _customUpdater;

		// Token: 0x04002459 RID: 9305
		private SecondTimer _secondTimer;

		// Token: 0x0400245A RID: 9306
		private AssetManager _assetManager;

		// Token: 0x0400245B RID: 9307
		private readonly LobbyEventsService _lobbyEventsService;

		// Token: 0x0400245C RID: 9308
		private Dictionary<SpecialOfferThemeTpye, string> _themeBundle;
	}
}
