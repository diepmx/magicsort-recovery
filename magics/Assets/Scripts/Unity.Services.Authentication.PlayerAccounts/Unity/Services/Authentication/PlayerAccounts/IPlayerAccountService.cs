using System;
using System.Threading.Tasks;
using Unity.Services.Core;

namespace Unity.Services.Authentication.PlayerAccounts
{
	public interface IPlayerAccountService
	{
		string AccessToken { get; }

		string IdToken { get; }

		string AccountPortalUrl { get; }

		IdToken IdTokenClaims { get; }

		bool IsSignedIn { get; }

		event Action SignedIn;

		event Action SignedOut;

		event Action<RequestFailedException> SignInFailed;

		Task StartSignInAsync(bool isSigningUp = false);

		Task RefreshTokenAsync();

		void SignOut();
	}
}
