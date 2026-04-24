using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Home.Common.Scripts;
using Modules.Infrastructure.Network.Http;

namespace Modules.Contexts.Application.ServerCommunication.Scripts.Login
{
	// Token: 0x02000B83 RID: 2947
	public class LoginService
	{
		// Token: 0x06006493 RID: 25747 RVA: 0x00020B00 File Offset: 0x0001ED00
		public LoginService(HttpProxy httpProxyLogin, IPlayerService playerService, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06006494 RID: 25748 RVA: 0x00020B08 File Offset: 0x0001ED08
		public void StartLoginRetryIfNeeded()
		{
		}

		// Token: 0x06006495 RID: 25749 RVA: 0x00020B0A File Offset: 0x0001ED0A
		public Task TryLoginUserAsync()
		{
			return null;
		}

		// Token: 0x06006496 RID: 25750 RVA: 0x00020B0D File Offset: 0x0001ED0D
		private Task RetryLogin()
		{
			return null;
		}

		// Token: 0x06006497 RID: 25751 RVA: 0x00020B10 File Offset: 0x0001ED10
		private Task HandleLateLoginSuccess()
		{
			return null;
		}

		// Token: 0x06006498 RID: 25752 RVA: 0x00020B13 File Offset: 0x0001ED13
		private bool ShouldOverwriteData()
		{
			return false;
		}

		// Token: 0x06006499 RID: 25753 RVA: 0x00020B16 File Offset: 0x0001ED16
		private Task RestartGame()
		{
			return null;
		}

		// Token: 0x0600649A RID: 25754 RVA: 0x00020B19 File Offset: 0x0001ED19
		public void SetPlayerIdleDetectionService(HomeIdleDetectionManager homeIdleDetectionManager)
		{
		}

		// Token: 0x0600649B RID: 25755 RVA: 0x00020B1B File Offset: 0x0001ED1B
		private void UpdateServiceData()
		{
		}

		// Token: 0x0600649C RID: 25756 RVA: 0x00020B1D File Offset: 0x0001ED1D
		public void TryUpdateAuthToken()
		{
		}

		// Token: 0x0600649D RID: 25757 RVA: 0x00020B1F File Offset: 0x0001ED1F
		public Task TryLoadDataFromRemote()
		{
			return null;
		}

		// Token: 0x0600649E RID: 25758 RVA: 0x00020B22 File Offset: 0x0001ED22
		public Task<bool> TryOverwriteRemoteData()
		{
			return null;
		}

		// Token: 0x04003AA4 RID: 15012
		public readonly TokenService TokenService;

		// Token: 0x04003AA5 RID: 15013
		private readonly LoginRemoteService _loginRemoteService;

		// Token: 0x04003AA6 RID: 15014
		private readonly IPlayerService _playerService;

		// Token: 0x04003AA7 RID: 15015
		private HomeIdleDetectionManager _homeIdleDetectionManager;

		// Token: 0x04003AA8 RID: 15016
		private ApiResponse<LoginResponse> _loginResponse;

		// Token: 0x04003AA9 RID: 15017
		private readonly float _maxCoolDownDurationAsSeconds;

		// Token: 0x04003AAA RID: 15018
		private readonly int _splashShowDurationMs;

		// Token: 0x04003AAB RID: 15019
		private readonly int _idleEndWaitDurationMs;

		// Token: 0x04003AAC RID: 15020
		private float _coolDownDurationAsSeconds;
	}
}
