using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Unity.Services.Core;
using Unity.Services.Core.Configuration.Internal;

namespace Unity.Services.Authentication.PlayerAccounts
{
	internal class PlayerAccountServiceInternal : IPlayerAccountService
	{
		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CHandleSignInRequestAsync_003Ed__60 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public PlayerAccountServiceInternal _003C_003E4__this;

			public Func<Task<SignInResponse>> signInRequest;

			private TaskAwaiter<SignInResponse> _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		private struct _003CStartSignInAsync_003Ed__53 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public PlayerAccountServiceInternal _003C_003E4__this;

			public bool isSigningUp;

			private TaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const string k_AccountPortalUrl = "https://player-account.unity.com";

		private const string k_AuthUrl = "https://player-login.unity.com/v1/oauth2/auth";

		private const string k_TokenUrl = "https://player-login.unity.com/v1/oauth2/token";

		private const string k_CodeChallengeMethod = "S256";

		private readonly ICloudProjectId m_CloudProjectId;

		private readonly IBrowserUtils m_BrowserUtils;

		private readonly IJwtDecoder m_JwtDecoder;

		private readonly INetworkHandler m_NetworkingClient;

		private readonly UnityPlayerAccountSettings m_Settings;

		public string AccountPortalUrl => null;

		public bool IsSignedIn => false;

		public string AccessToken { get; internal set; }

		public string IdToken { get; internal set; }

		public string RefreshToken { get; internal set; }

		public IdToken IdTokenClaims { get; internal set; }

		internal PlayerAccountState SignInState { get; set; }

		internal string RedirectUri { get; set; }

		internal string CodeVerifier { get; set; }

		internal string ClientId => null;

		public event Action SignedIn
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action SignedOut
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<RequestFailedException> SignInFailed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		internal PlayerAccountServiceInternal(UnityPlayerAccountSettings settings, ICloudProjectId cloudProjectId, IJwtDecoder jwtDecoder, INetworkHandler networkingClient)
		{
		}

		[AsyncStateMachine(typeof(_003CStartSignInAsync_003Ed__53))]
		public Task StartSignInAsync(bool isSigningUp = false)
		{
			return null;
		}

		public Task RefreshTokenAsync()
		{
			return null;
		}

		public void SignOut()
		{
		}

		private string BuildAuthorizationRequestUrl(bool isSigningUp)
		{
			return null;
		}

		private void OnDeepLinkActivated(string url)
		{
		}

		private void OnAuthCodeReceived(string code)
		{
		}

		private Task SignInRequestAsync(string code, string codeVerifier, string redirectUri)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CHandleSignInRequestAsync_003Ed__60))]
		private Task HandleSignInRequestAsync(Func<Task<SignInResponse>> signInRequest)
		{
			return null;
		}

		private void SendSignInFailedEvent(RequestFailedException exception, bool forceSignOut)
		{
		}

		internal void CompleteSignIn(SignInResponse signInResponse)
		{
		}
	}
}
