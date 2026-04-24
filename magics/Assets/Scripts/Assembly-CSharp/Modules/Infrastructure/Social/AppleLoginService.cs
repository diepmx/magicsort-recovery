using System;
using AppleAuth;
using AppleAuth.Enums;
using AppleAuth.Interfaces;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000D6 RID: 214
	public class AppleLoginService : IService, IInitializable, IDisposable, IFrameUpdate
	{
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x000033BA File Offset: 0x000015BA
		private bool PlatformSupported
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x000033BD File Offset: 0x000015BD
		public bool CanSignIn
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x000033C0 File Offset: 0x000015C0
		private bool CanSignOut
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x000033C3 File Offset: 0x000015C3
		public void Initialize()
		{
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x000033C5 File Offset: 0x000015C5
		public void Dispose()
		{
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x000033C7 File Offset: 0x000015C7
		public void FrameUpdate(float elapsedSeconds)
		{
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x000033C9 File Offset: 0x000015C9
		private void SignInFailed()
		{
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x000033CB File Offset: 0x000015CB
		private void SignInCancelled()
		{
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x000033CD File Offset: 0x000015CD
		public void SignIn()
		{
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x000033CF File Offset: 0x000015CF
		private bool PerformLoginUsingSavedAuthentication()
		{
			return false;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x000033D2 File Offset: 0x000015D2
		private void PerformQuickLogin()
		{
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x000033D4 File Offset: 0x000015D4
		private void PerformFullLogin()
		{
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x000033D6 File Offset: 0x000015D6
		public void SignOut()
		{
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x000033D8 File Offset: 0x000015D8
		private void OnAppleCredentialStateReceived(ApplePlatformUserCredentials credentials, CredentialState credentialState)
		{
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x000033DA File Offset: 0x000015DA
		private void OnAppleSigninSuccess(ICredential credential)
		{
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x000033DC File Offset: 0x000015DC
		private void OnAppleSigninSuccess(ApplePlatformUserCredentials credential, ApplePlatformUserIdentification identification)
		{
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x000033DE File Offset: 0x000015DE
		private void OnAppleSignInFail(IAppleError error, bool isQuickLogin)
		{
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x000033E0 File Offset: 0x000015E0
		private void OnAppleSignInFail(AuthorizationErrorCode errorCode, string errorMsg, bool isQuickLogin)
		{
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x000033E2 File Offset: 0x000015E2
		private ApplePlatformUserIdentification TryGetSavedIdentificationData()
		{
			return null;
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x000033E5 File Offset: 0x000015E5
		private ApplePlatformUserIdentification TryUpdateIdentificationData(IAppleIDCredential credential)
		{
			return null;
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x000033E8 File Offset: 0x000015E8
		private bool IsTokenExpired(long expirationTime)
		{
			return false;
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x000033EB File Offset: 0x000015EB
		private bool GetTokenData(IAppleIDCredential credential, out string userId, out string token, out long expirationTime)
		{
			userId = null;
			token = null;
			expirationTime = 0L;
			return false;
		}

		// Token: 0x040002F2 RID: 754
		private const string SaveAuthenticationKey = "apple_user_authentication_data";

		// Token: 0x040002F3 RID: 755
		private const string SavedIdentificationKey = "apple_user_identification_data";

		// Token: 0x040002F4 RID: 756
		private AppleAuthManager _appleAuthManager;

		// Token: 0x040002F5 RID: 757
		private string _authorizationToken;

		// Token: 0x040002F6 RID: 758
		private CustomUpdater _customUpdater;
	}
}
