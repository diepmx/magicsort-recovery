using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.Compensation.Scripts
{
	// Token: 0x02000819 RID: 2073
	public class CompensationService : IRestartableService, IService, IInitializable, IDisposable, IDataInitializable
	{
		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x06004288 RID: 17032 RVA: 0x00015F20 File Offset: 0x00014120
		public CompensationDataService DataService { get; }

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x06004289 RID: 17033 RVA: 0x00015F28 File Offset: 0x00014128
		public CompensationStateService StateService { get; }

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x0600428A RID: 17034 RVA: 0x00015F30 File Offset: 0x00014130
		private CompensationRemoteService RemoteService { get; }

		// Token: 0x0600428B RID: 17035 RVA: 0x00015F38 File Offset: 0x00014138
		public CompensationService(CompensationDataService dataService, CompensationStateService stateService, CompensationRemoteService remoteService, CustomUpdater customUpdater)
		{
		}

		// Token: 0x0600428C RID: 17036 RVA: 0x00015F40 File Offset: 0x00014140
		public void Initialize()
		{
		}

		// Token: 0x0600428D RID: 17037 RVA: 0x00015F42 File Offset: 0x00014142
		public void Dispose()
		{
		}

		// Token: 0x0600428E RID: 17038 RVA: 0x00015F44 File Offset: 0x00014144
		public void InitializeData()
		{
		}

		// Token: 0x0600428F RID: 17039 RVA: 0x00015F46 File Offset: 0x00014146
		private void TryFetchData()
		{
		}

		// Token: 0x06004290 RID: 17040 RVA: 0x00015F48 File Offset: 0x00014148
		private Task SendGetCompensationRequest()
		{
			return null;
		}

		// Token: 0x06004291 RID: 17041 RVA: 0x00015F4B File Offset: 0x0001414B
		private void RetrySendGetCompensationRequest()
		{
		}

		// Token: 0x06004292 RID: 17042 RVA: 0x00015F4D File Offset: 0x0001414D
		private Task TrySendClaimCompensationRequest()
		{
			return null;
		}

		// Token: 0x06004293 RID: 17043 RVA: 0x00015F50 File Offset: 0x00014150
		private Task SendClaimCompensationRequest(string compensationId)
		{
			return null;
		}

		// Token: 0x06004294 RID: 17044 RVA: 0x00015F53 File Offset: 0x00014153
		public void ClaimReward()
		{
		}

		// Token: 0x040025E1 RID: 9697
		private const int RetryLimit = 5;

		// Token: 0x040025E2 RID: 9698
		private const int RetryDelayInSeconds = 30;

		// Token: 0x040025E6 RID: 9702
		private readonly CustomUpdater _customUpdater;

		// Token: 0x040025E7 RID: 9703
		private NewSecondTimer _secondTimer;

		// Token: 0x040025E8 RID: 9704
		private int _retryCount;
	}
}
