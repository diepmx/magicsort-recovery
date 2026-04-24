using System;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.WelcomeBack.Scripts
{
	// Token: 0x02000771 RID: 1905
	public class WelcomeBackStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06003C04 RID: 15364 RVA: 0x00013C13 File Offset: 0x00011E13
		public WelcomeBackStateService(WelcomeBackService welcomeBackService)
		{
		}

		// Token: 0x06003C05 RID: 15365 RVA: 0x00013C1B File Offset: 0x00011E1B
		public void Initialize()
		{
		}

		// Token: 0x06003C06 RID: 15366 RVA: 0x00013C1D File Offset: 0x00011E1D
		public void Dispose()
		{
		}

		// Token: 0x06003C07 RID: 15367 RVA: 0x00013C1F File Offset: 0x00011E1F
		public void UpdateState()
		{
		}

		// Token: 0x06003C08 RID: 15368 RVA: 0x00029B8C File Offset: 0x00027D8C
		private WelcomeBackState GetState()
		{
			return WelcomeBackState.IsDisabled;
		}

		// Token: 0x06003C09 RID: 15369 RVA: 0x00013C21 File Offset: 0x00011E21
		public bool CanSendRequest()
		{
			return false;
		}

		// Token: 0x06003C0A RID: 15370 RVA: 0x00013C24 File Offset: 0x00011E24
		public bool CanClaimReward()
		{
			return false;
		}

		// Token: 0x06003C0B RID: 15371 RVA: 0x00013C27 File Offset: 0x00011E27
		public bool ShouldShowPopup()
		{
			return false;
		}

		// Token: 0x04002282 RID: 8834
		private readonly WelcomeBackService _welcomeBackService;

		// Token: 0x04002283 RID: 8835
		private WelcomeBackState _lastState;
	}
}
