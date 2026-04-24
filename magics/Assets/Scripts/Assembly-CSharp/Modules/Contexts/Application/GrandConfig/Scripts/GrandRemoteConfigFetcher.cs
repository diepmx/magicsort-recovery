using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.FirebaseNS.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;

namespace Modules.Contexts.Application.GrandConfig.Scripts
{
	// Token: 0x02000BD0 RID: 3024
	public class GrandRemoteConfigFetcher
	{
		// Token: 0x170013AC RID: 5036
		// (get) Token: 0x06006884 RID: 26756 RVA: 0x00021D27 File Offset: 0x0001FF27
		// (set) Token: 0x06006885 RID: 26757 RVA: 0x00021D2F File Offset: 0x0001FF2F
		public GrandRemoteConfigResponse RegularLevelsResult { get; private set; }

		// Token: 0x170013AD RID: 5037
		// (get) Token: 0x06006886 RID: 26758 RVA: 0x00021D38 File Offset: 0x0001FF38
		// (set) Token: 0x06006887 RID: 26759 RVA: 0x00021D40 File Offset: 0x0001FF40
		public GrandRemoteDailyLevelsConfigResponse DailyLevelsResult { get; private set; }

		// Token: 0x06006888 RID: 26760 RVA: 0x00021D49 File Offset: 0x0001FF49
		public GrandRemoteConfigFetcher(FirebaseRemoteConfigs firebaseRemoteConfigs, GrandRemoteConfigRemoteService configFetcher)
		{
		}

		// Token: 0x06006889 RID: 26761 RVA: 0x00021D51 File Offset: 0x0001FF51
		public Task<ApiResponse<GrandRemoteConfigResponse>> FetchRegularLevelsConfigWithTimeout(int progress)
		{
			return null;
		}

		// Token: 0x0600688A RID: 26762 RVA: 0x00021D54 File Offset: 0x0001FF54
		public void RetryFetchingRegularLevels(Action onSuccessAction, int progress)
		{
		}

		// Token: 0x0600688B RID: 26763 RVA: 0x00021D56 File Offset: 0x0001FF56
		public Task<ApiResponse<GrandRemoteDailyLevelsConfigResponse>> FetchDailyConfigWithTimeout()
		{
			return null;
		}

		// Token: 0x0600688C RID: 26764 RVA: 0x00021D59 File Offset: 0x0001FF59
		public void RetryFetchingDailyLevelsConfig(Action onSuccessAction)
		{
		}

		// Token: 0x04003CE3 RID: 15587
		private FirebaseRemoteConfigs _firebaseRemoteConfigs;

		// Token: 0x04003CE4 RID: 15588
		private readonly GrandRemoteConfigRemoteService _configFetcher;

		// Token: 0x04003CE5 RID: 15589
		private const int FetchTimeoutMilliseconds = 2500;

		// Token: 0x04003CE6 RID: 15590
		private const int MaxAttemptCount = 10;

		// Token: 0x04003CE8 RID: 15592
		private int _regularLevelAttemptCount;

		// Token: 0x04003CEA RID: 15594
		private int _dailyLevelAttemptCount;
	}
}
