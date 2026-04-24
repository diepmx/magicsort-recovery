using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Ads.Scripts.ConfigService;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Infrastructure.DI;

namespace Modules.Contexts.Application.Ads.Scripts
{
	// Token: 0x02000C23 RID: 3107
	public class Rewarded
	{
		// Token: 0x06006D44 RID: 27972 RVA: 0x000230FC File Offset: 0x000212FC
		public Rewarded(CustomUpdater customUpdater, IPlayerService playerService, AdConfigService adConfigService)
		{
		}

		// Token: 0x06006D45 RID: 27973 RVA: 0x00023104 File Offset: 0x00021304
		public void Initialize()
		{
		}

		// Token: 0x06006D46 RID: 27974 RVA: 0x00023106 File Offset: 0x00021306
		private void OnRewardedAdReviewCreativeIdGeneratedEvent(string adUnitIdentifier, string adReviewCreativeId, MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D47 RID: 27975 RVA: 0x00023108 File Offset: 0x00021308
		private void LoadRewardedAd()
		{
		}

		// Token: 0x06006D48 RID: 27976 RVA: 0x0002310A File Offset: 0x0002130A
		public Task<bool> Show(AdRequestSource adRequestSource)
		{
			return null;
		}

		// Token: 0x06006D49 RID: 27977 RVA: 0x0002310D File Offset: 0x0002130D
		public bool IsReady()
		{
			return false;
		}

		// Token: 0x06006D4A RID: 27978 RVA: 0x00023110 File Offset: 0x00021310
		private void OnRewardedAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D4B RID: 27979 RVA: 0x00023112 File Offset: 0x00021312
		private void OnRewardedAdFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
		{
		}

		// Token: 0x06006D4C RID: 27980 RVA: 0x00023114 File Offset: 0x00021314
		private void OnRewardedAdFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D4D RID: 27981 RVA: 0x00023116 File Offset: 0x00021316
		private void OnRewardedAdDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D4E RID: 27982 RVA: 0x00023118 File Offset: 0x00021318
		private void OnRewardedAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D4F RID: 27983 RVA: 0x0002311A File Offset: 0x0002131A
		private void OnRewardedAdDismissedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D50 RID: 27984 RVA: 0x0002311C File Offset: 0x0002131C
		private void OnRewardedAdReceivedRewardEvent(string adUnitId, MaxSdkBase.Reward reward, MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D51 RID: 27985 RVA: 0x0002311E File Offset: 0x0002131E
		private void OnRewardedAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D52 RID: 27986 RVA: 0x00023120 File Offset: 0x00021320
		private void SendAdjustAdImpression(MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D53 RID: 27987 RVA: 0x00023122 File Offset: 0x00021322
		private void TrackAdRevenue(MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x04003E83 RID: 16003
		private const string RewardedAdUnitId = "bafca2515b7c993b";

		// Token: 0x04003E84 RID: 16004
		private int _rewardedRetryAttempt;

		// Token: 0x04003E85 RID: 16005
		private CustomUpdater _customUpdater;

		// Token: 0x04003E86 RID: 16006
		private TaskCompletionSource<bool> _showTask;

		// Token: 0x04003E87 RID: 16007
		private int _loadedAdCount;

		// Token: 0x04003E88 RID: 16008
		private AdRequestSource _adRequestSource;

		// Token: 0x04003E89 RID: 16009
		private MaxSdkBase.AdInfo _lastLoadedAdInfo;

		// Token: 0x04003E8A RID: 16010
		private IPlayerService _playerService;

		// Token: 0x04003E8B RID: 16011
		private AdConfigService _adConfigService;
	}
}
