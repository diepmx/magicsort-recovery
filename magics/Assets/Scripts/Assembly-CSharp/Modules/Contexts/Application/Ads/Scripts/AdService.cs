using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Ads.Scripts.ConfigService;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Contexts.Home.Store.Scripts;
using Modules.Infrastructure.DI;

namespace Modules.Contexts.Application.Ads.Scripts
{
	// Token: 0x02000C1D RID: 3101
	public class AdService
	{
		// Token: 0x17001466 RID: 5222
		// (get) Token: 0x06006D09 RID: 27913 RVA: 0x00023054 File Offset: 0x00021254
		public TaskCompletionSource<bool> InitializeSdkTaskCompletionSource
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001467 RID: 5223
		// (get) Token: 0x06006D0A RID: 27914 RVA: 0x00023057 File Offset: 0x00021257
		public bool IsInitialized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06006D0B RID: 27915 RVA: 0x0002305A File Offset: 0x0002125A
		public AdService(CustomUpdater customUpdater, IPlayerService playerService, InAppPurchaseHistoryService inAppPurchaseHistoryService, AdConfigService adConfigService)
		{
		}

		// Token: 0x06006D0C RID: 27916 RVA: 0x00023062 File Offset: 0x00021262
		private AdConfigModel GetAdConfigModel()
		{
			return null;
		}

		// Token: 0x06006D0D RID: 27917 RVA: 0x00023065 File Offset: 0x00021265
		public void Initialize(bool hasUserConsent)
		{
		}

		// Token: 0x06006D0E RID: 27918 RVA: 0x00023067 File Offset: 0x00021267
		private void InitializeAds()
		{
		}

		// Token: 0x06006D0F RID: 27919 RVA: 0x00023069 File Offset: 0x00021269
		public bool IsAnyAdsEnabledFromConfigExceptRewarded()
		{
			return false;
		}

		// Token: 0x06006D10 RID: 27920 RVA: 0x0002306C File Offset: 0x0002126C
		public bool CanShowLaterInterstitial()
		{
			return false;
		}

		// Token: 0x06006D11 RID: 27921 RVA: 0x0002306F File Offset: 0x0002126F
		public bool CanShowEarlyInterstitial()
		{
			return false;
		}

		// Token: 0x06006D12 RID: 27922 RVA: 0x00023072 File Offset: 0x00021272
		public bool CanShowInterWithoutFrequency()
		{
			return false;
		}

		// Token: 0x06006D13 RID: 27923 RVA: 0x00023075 File Offset: 0x00021275
		public bool CanShowInterstitial()
		{
			return false;
		}

		// Token: 0x06006D14 RID: 27924 RVA: 0x00023078 File Offset: 0x00021278
		public Task<bool> ShowInterstitial(AdRequestSource adRequestSource)
		{
			return null;
		}

		// Token: 0x06006D15 RID: 27925 RVA: 0x0002307B File Offset: 0x0002127B
		public void ForceShowInterstitial(AdRequestSource adRequestSource)
		{
		}

		// Token: 0x06006D16 RID: 27926 RVA: 0x0002307D File Offset: 0x0002127D
		public Task<bool> ShowRewarded(AdRequestSource adRequestSource)
		{
			return null;
		}

		// Token: 0x06006D17 RID: 27927 RVA: 0x00023080 File Offset: 0x00021280
		public void ShowBanner()
		{
		}

		// Token: 0x06006D18 RID: 27928 RVA: 0x00023082 File Offset: 0x00021282
		public void ForceShowBanner()
		{
		}

		// Token: 0x06006D19 RID: 27929 RVA: 0x00023084 File Offset: 0x00021284
		public void HideBanner()
		{
		}

		// Token: 0x06006D1A RID: 27930 RVA: 0x00023086 File Offset: 0x00021286
		public bool ShouldShow2XRewarded()
		{
			return false;
		}

		// Token: 0x06006D1B RID: 27931 RVA: 0x00023089 File Offset: 0x00021289
		public int Get2XRewardedCoinAmount(LevelDifficultyType levelDifficultyType)
		{
			return 0;
		}

		// Token: 0x06006D1C RID: 27932 RVA: 0x0002308C File Offset: 0x0002128C
		public bool ShouldShowLifeRewarded()
		{
			return false;
		}

		// Token: 0x06006D1D RID: 27933 RVA: 0x0002308F File Offset: 0x0002128F
		public bool IsRewardedReady()
		{
			return false;
		}

		// Token: 0x06006D1E RID: 27934 RVA: 0x00023092 File Offset: 0x00021292
		public bool IsEndlessPortalDisabled()
		{
			return false;
		}

		// Token: 0x06006D1F RID: 27935 RVA: 0x00023095 File Offset: 0x00021295
		public bool IsChooseOneSpecialOfferDisabled()
		{
			return false;
		}

		// Token: 0x06006D20 RID: 27936 RVA: 0x00023098 File Offset: 0x00021298
		public bool IsPlayOnWithRewardedEnabled()
		{
			return false;
		}

		// Token: 0x06006D21 RID: 27937 RVA: 0x0002309B File Offset: 0x0002129B
		public int GetDailyPlayOnRewardedLimit()
		{
			return 0;
		}

		// Token: 0x06006D22 RID: 27938 RVA: 0x0002AD5C File Offset: 0x00028F5C
		public PlayOnWithRewardedVariantType GetPlayOnWithRewardedBehaviour()
		{
			return PlayOnWithRewardedVariantType.AddExtraBottle;
		}

		// Token: 0x06006D23 RID: 27939 RVA: 0x0002309E File Offset: 0x0002129E
		public int GetPlayOnWithRewardedFirstLevelToShow()
		{
			return 0;
		}

		// Token: 0x04003E54 RID: 15956
		private CustomUpdater _customUpdater;

		// Token: 0x04003E55 RID: 15957
		private const string ApplovinMaxSDKKey = "dTawXlZHlIg8DPrgRq6bEf4nV8J99J1dCpvH3g7MTCR64bw5BTMtOBc6iFBT_ddexfTgi19OlEENH_mqPP67G7";

		// Token: 0x04003E56 RID: 15958
		private Interstitial _interstitial;

		// Token: 0x04003E57 RID: 15959
		private Rewarded _rewarded;

		// Token: 0x04003E58 RID: 15960
		private IPlayerService _playerService;

		// Token: 0x04003E59 RID: 15961
		private AdConfigService _adConfigService;

		// Token: 0x04003E5A RID: 15962
		private InAppPurchaseHistoryService _inAppPurchaseHistoryService;

		// Token: 0x04003E5B RID: 15963
		private TaskCompletionSource<bool> _initializeSdkTaskCompletionSource;
	}
}
