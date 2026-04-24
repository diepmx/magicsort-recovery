using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000CD RID: 205
	public class AppleLoginHandler : IService, IInitializable, IDisposable
	{
		// Token: 0x06000531 RID: 1329 RVA: 0x000032E6 File Offset: 0x000014E6
		public AppleLoginHandler(AppleLoginService appleLoginService, IPlayerService playerService, RemoteConfigs remoteConfigs)
		{
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x000032EE File Offset: 0x000014EE
		public bool IsEnabled()
		{
			return false;
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x000032F1 File Offset: 0x000014F1
		public void Dispose()
		{
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x000032F3 File Offset: 0x000014F3
		public void Initialize()
		{
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x000032F5 File Offset: 0x000014F5
		public Task SignIn()
		{
			return null;
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x000032F8 File Offset: 0x000014F8
		private Task SignInAppleAsync()
		{
			return null;
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x000032FB File Offset: 0x000014FB
		private Task HandleAppleLoginResponse(AppleLoginResponseModel responseModel)
		{
			return null;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x000032FE File Offset: 0x000014FE
		private Task<AppleLoginResultPopupArguments> SyncBackendWithAppleId(string id)
		{
			return null;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00003301 File Offset: 0x00001501
		private void OnSignedIn(AppleLoginResponseModel result)
		{
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00003303 File Offset: 0x00001503
		public Task SignOut()
		{
			return null;
		}

		// Token: 0x040002C5 RID: 709
		private AppleLoginService _appleLoginService;

		// Token: 0x040002C6 RID: 710
		private IPlayerService _playerService;

		// Token: 0x040002C7 RID: 711
		private RemoteConfigs _remoteConfigs;

		// Token: 0x040002C8 RID: 712
		private TaskCompletionSource<AppleLoginResponseModel> _appleSignInTaskCompletionSource;
	}
}
