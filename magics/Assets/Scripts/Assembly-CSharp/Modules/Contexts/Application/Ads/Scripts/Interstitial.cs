using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Ads.Scripts.ConfigService;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Infrastructure.DI;

namespace Modules.Contexts.Application.Ads.Scripts
{
	// Token: 0x02000C21 RID: 3105
	public class Interstitial
	{
		// Token: 0x17001468 RID: 5224
		// (get) Token: 0x06006D32 RID: 27954 RVA: 0x000230C3 File Offset: 0x000212C3
		// (set) Token: 0x06006D33 RID: 27955 RVA: 0x000230CB File Offset: 0x000212CB
		public DateTime LastInterstitialShownTime { get; private set; }

		// Token: 0x06006D34 RID: 27956 RVA: 0x000230D4 File Offset: 0x000212D4
		public Interstitial(CustomUpdater customUpdater, IPlayerService playerService, AdConfigService adConfigService)
		{
		}

		// Token: 0x06006D35 RID: 27957 RVA: 0x000230DC File Offset: 0x000212DC
		public void Initialize()
		{
		}

		// Token: 0x06006D36 RID: 27958 RVA: 0x000230DE File Offset: 0x000212DE
		private void OnInterstitialAdReviewCreativeIdGeneratedEvent(string adUnitIdentifier, string adReviewCreativeId, MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D37 RID: 27959 RVA: 0x000230E0 File Offset: 0x000212E0
		public void ResetLastInterstitialShownTime()
		{
		}

		// Token: 0x06006D38 RID: 27960 RVA: 0x000230E2 File Offset: 0x000212E2
		private void LoadInterstitial()
		{
		}

		// Token: 0x06006D39 RID: 27961 RVA: 0x000230E4 File Offset: 0x000212E4
		public Task<bool> Show(AdRequestSource adRequestSource)
		{
			return null;
		}

		// Token: 0x06006D3A RID: 27962 RVA: 0x000230E7 File Offset: 0x000212E7
		public bool IsReady()
		{
			return false;
		}

		// Token: 0x06006D3B RID: 27963 RVA: 0x000230EA File Offset: 0x000212EA
		private void OnInterstitialLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D3C RID: 27964 RVA: 0x000230EC File Offset: 0x000212EC
		private void OnInterstitialLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
		{
		}

		// Token: 0x06006D3D RID: 27965 RVA: 0x000230EE File Offset: 0x000212EE
		private void InterstitialFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D3E RID: 27966 RVA: 0x000230F0 File Offset: 0x000212F0
		private void OnInterstitialHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D3F RID: 27967 RVA: 0x000230F2 File Offset: 0x000212F2
		private void OnInterstitialRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D40 RID: 27968 RVA: 0x000230F4 File Offset: 0x000212F4
		private void OnInterstitialClickedEvent(string arg1, MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D41 RID: 27969 RVA: 0x000230F6 File Offset: 0x000212F6
		private void OnAdDisplayedEvent(string arg1, MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D42 RID: 27970 RVA: 0x000230F8 File Offset: 0x000212F8
		private void SendAdjustAdImpression(MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D43 RID: 27971 RVA: 0x000230FA File Offset: 0x000212FA
		private void TrackAdRevenue(MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x04003E6E RID: 15982
		private const string InterstitialAdUnitId = "b46823fb5e293c9e";

		// Token: 0x04003E6F RID: 15983
		private int _interstitialRetryAttempt;

		// Token: 0x04003E70 RID: 15984
		private CustomUpdater _customUpdater;

		// Token: 0x04003E71 RID: 15985
		private IPlayerService _playerService;

		// Token: 0x04003E73 RID: 15987
		private AdRequestSource _adRequestSource;

		// Token: 0x04003E74 RID: 15988
		private int _paidAdCount;

		// Token: 0x04003E75 RID: 15989
		private int _loadedAdCount;

		// Token: 0x04003E76 RID: 15990
		private TaskCompletionSource<bool> _interstitialShowTcs;

		// Token: 0x04003E77 RID: 15991
		private MaxSdkBase.AdInfo _lastLoadedAdInfo;

		// Token: 0x04003E78 RID: 15992
		private AdConfigService _adConfigService;
	}
}
