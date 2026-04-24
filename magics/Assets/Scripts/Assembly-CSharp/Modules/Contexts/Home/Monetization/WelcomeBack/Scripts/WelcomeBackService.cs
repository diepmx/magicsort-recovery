using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Notification.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.WelcomeBack.Scripts
{
	// Token: 0x0200076F RID: 1903
	public class WelcomeBackService : IRestartableService, IService, IInitializable, IDisposable, IDataInitializable
	{
		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06003BF5 RID: 15349 RVA: 0x00013BE9 File Offset: 0x00011DE9
		public bool IsEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06003BF6 RID: 15350 RVA: 0x00013BEC File Offset: 0x00011DEC
		public WelcomeBackDataService DataService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06003BF7 RID: 15351 RVA: 0x00013BEF File Offset: 0x00011DEF
		public WelcomeBackStateService StateService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06003BF8 RID: 15352 RVA: 0x00013BF2 File Offset: 0x00011DF2
		public WelcomeBackService(WelcomeBackDataService dataService, WelcomeBackStateService stateService, WelcomeBackRemoteService remoteService, NotificationService notificationService, RemoteConfigs remoteConfigs, CustomUpdater customUpdater)
		{
		}

		// Token: 0x06003BF9 RID: 15353 RVA: 0x00013BFA File Offset: 0x00011DFA
		public void Initialize()
		{
		}

		// Token: 0x06003BFA RID: 15354 RVA: 0x00013BFC File Offset: 0x00011DFC
		public void Dispose()
		{
		}

		// Token: 0x06003BFB RID: 15355 RVA: 0x00013BFE File Offset: 0x00011DFE
		public void InitializeData()
		{
		}

		// Token: 0x06003BFC RID: 15356 RVA: 0x00013C00 File Offset: 0x00011E00
		private void ScheduleWelcomeBackNotification()
		{
		}

		// Token: 0x06003BFD RID: 15357 RVA: 0x00013C02 File Offset: 0x00011E02
		private void TryFetchData()
		{
		}

		// Token: 0x06003BFE RID: 15358 RVA: 0x00013C04 File Offset: 0x00011E04
		private Task SendGetWelcomeBackRequest()
		{
			return null;
		}

		// Token: 0x06003BFF RID: 15359 RVA: 0x00013C07 File Offset: 0x00011E07
		private void RetrySendGetWelcomeBackRequest()
		{
		}

		// Token: 0x06003C00 RID: 15360 RVA: 0x00013C09 File Offset: 0x00011E09
		private Task TrySendClaimWelcomeBackRequest()
		{
			return null;
		}

		// Token: 0x06003C01 RID: 15361 RVA: 0x00013C0C File Offset: 0x00011E0C
		private Task SendClaimWelcomeBackRequest(string welcomeBackId)
		{
			return null;
		}

		// Token: 0x06003C02 RID: 15362 RVA: 0x00013C0F File Offset: 0x00011E0F
		public void ClaimReward()
		{
		}

		// Token: 0x04002274 RID: 8820
		private const int RetryLimit = 5;

		// Token: 0x04002275 RID: 8821
		private const int RetryDelayInSeconds = 10;

		// Token: 0x04002276 RID: 8822
		private readonly WelcomeBackDataService _dataService;

		// Token: 0x04002277 RID: 8823
		private readonly WelcomeBackStateService _stateService;

		// Token: 0x04002278 RID: 8824
		private readonly WelcomeBackRemoteService _remoteService;

		// Token: 0x04002279 RID: 8825
		private readonly NotificationService _notificationService;

		// Token: 0x0400227A RID: 8826
		private readonly CustomUpdater _customUpdater;

		// Token: 0x0400227B RID: 8827
		private readonly RemoteConfigs _remoteConfigs;

		// Token: 0x0400227C RID: 8828
		private NewSecondTimer _secondTimer;

		// Token: 0x0400227D RID: 8829
		private int _retryCount;
	}
}
