using System;

namespace Modules.Contexts.Application.Ads.Scripts
{
	// Token: 0x02000C1F RID: 3103
	public class Banner
	{
		// Token: 0x06006D29 RID: 27945 RVA: 0x000230B1 File Offset: 0x000212B1
		public void Initialize()
		{
		}

		// Token: 0x06006D2A RID: 27946 RVA: 0x000230B3 File Offset: 0x000212B3
		public void Show()
		{
		}

		// Token: 0x06006D2B RID: 27947 RVA: 0x000230B5 File Offset: 0x000212B5
		public void Hide()
		{
		}

		// Token: 0x06006D2C RID: 27948 RVA: 0x000230B7 File Offset: 0x000212B7
		private void OnBannerAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D2D RID: 27949 RVA: 0x000230B9 File Offset: 0x000212B9
		private void OnBannerAdFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
		{
		}

		// Token: 0x06006D2E RID: 27950 RVA: 0x000230BB File Offset: 0x000212BB
		private void OnBannerAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D2F RID: 27951 RVA: 0x000230BD File Offset: 0x000212BD
		private void OnBannerAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D30 RID: 27952 RVA: 0x000230BF File Offset: 0x000212BF
		private void SendAdjustAdImpression(MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x06006D31 RID: 27953 RVA: 0x000230C1 File Offset: 0x000212C1
		private void TrackAdRevenue(MaxSdkBase.AdInfo adInfo)
		{
		}

		// Token: 0x04003E5C RID: 15964
		private const string BannerAdUnitId = "dafc9a6b98ca5ab9";

		// Token: 0x04003E5D RID: 15965
		private bool isBannerShowRequested;

		// Token: 0x04003E5E RID: 15966
		private int _paidAdCount;

		// Token: 0x04003E5F RID: 15967
		private int _loadedAdCount;
	}
}
