using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Home.Profile.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000D8 RID: 216
	public class FacebookLoginHandler : IService, IInitializable, IDisposable
	{
		// Token: 0x06000582 RID: 1410 RVA: 0x00003421 File Offset: 0x00001621
		public FacebookLoginHandler(FacebookLoginService facebookLoginService, IPlayerService playerService, ProfileSpriteService profileSpriteService)
		{
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00003429 File Offset: 0x00001629
		public void Initialize()
		{
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0000342B File Offset: 0x0000162B
		public void Dispose()
		{
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0000342D File Offset: 0x0000162D
		public Task SignIn()
		{
			return null;
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x00003430 File Offset: 0x00001630
		private Task SignInFacebookAsync()
		{
			return null;
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x00003433 File Offset: 0x00001633
		private void OnSignedIn(FacebookLoginResponseModel result)
		{
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x00003435 File Offset: 0x00001635
		private Task HandleFacebookLoginResponse(FacebookLoginResponseModel responseModel)
		{
			return null;
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00003438 File Offset: 0x00001638
		private Task<FacebookLoginResultPopupArguments> SyncBackendWithFacebookId(string id, string imageUrl, string name, List<string> friends)
		{
			return null;
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0000343B File Offset: 0x0000163B
		public Task SignOut()
		{
			return null;
		}

		// Token: 0x040002F9 RID: 761
		private FacebookLoginService _facebookLoginService;

		// Token: 0x040002FA RID: 762
		private IPlayerService _playerService;

		// Token: 0x040002FB RID: 763
		private ProfileSpriteService _profileSpriteService;

		// Token: 0x040002FC RID: 764
		private TaskCompletionSource<FacebookLoginResponseModel> _facebookSignInTaskCompletionSource;
	}
}
