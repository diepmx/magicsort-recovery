using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Facebook.Unity;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using UnityEngine;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000DE RID: 222
	public class FacebookLoginService : IService, IInitializable, IDisposable
	{
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x000034F4 File Offset: 0x000016F4
		public bool CanSignIn
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x000034F7 File Offset: 0x000016F7
		public bool CanSignOut
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x000034FA File Offset: 0x000016FA
		public void Initialize()
		{
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x000034FC File Offset: 0x000016FC
		public void Dispose()
		{
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x000034FE File Offset: 0x000016FE
		public void OnFacebookInitialized()
		{
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00003500 File Offset: 0x00001700
		private void UpdateAdConsent()
		{
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00003502 File Offset: 0x00001702
		public void SignIn()
		{
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x00003504 File Offset: 0x00001704
		private void PerformSDKSignIn()
		{
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00003506 File Offset: 0x00001706
		private void OnSignedIn(ILoginResult result)
		{
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00003508 File Offset: 0x00001708
		private void OnSignedInWithToken(string token)
		{
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0000350A File Offset: 0x0000170A
		private void OnSignedInWithAuthToken(string token)
		{
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0000350C File Offset: 0x0000170C
		private void RequestUserInfoWhenAuthTokenReceive()
		{
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0000350E File Offset: 0x0000170E
		private void CurrentProfileReceived(IProfileResult result)
		{
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00003510 File Offset: 0x00001710
		private void RequestUserInfoWhenAccessTokenReceive()
		{
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00003512 File Offset: 0x00001712
		private void UserIdentificationReceived(IGraphResult result)
		{
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x00003514 File Offset: 0x00001714
		private void RequestFriendsList(string id, string imageUrl, string displayName)
		{
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00003516 File Offset: 0x00001716
		private void FriendsListReceived(IGraphResult result, string id, string imageUrl, string displayName)
		{
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00003518 File Offset: 0x00001718
		private void LoadProfilePhoto(string url)
		{
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0000351A File Offset: 0x0000171A
		private Task LoadAndSaveImage(string url)
		{
			return null;
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0000351D File Offset: 0x0000171D
		public Task<Texture2D> LoadImageAsync(string url)
		{
			return null;
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00003520 File Offset: 0x00001720
		private void OnRequestCompleted(AsyncOperation obj)
		{
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00003522 File Offset: 0x00001722
		private void ProcessAPIError(IResult result)
		{
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00003524 File Offset: 0x00001724
		public void SignOut()
		{
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00003526 File Offset: 0x00001726
		public List<string> GetFacebookFriends()
		{
			return null;
		}

		// Token: 0x04000321 RID: 801
		private static readonly string[] FBPermissions;

		// Token: 0x04000322 RID: 802
		private bool _sdkInitialized;

		// Token: 0x04000323 RID: 803
		private string _accessToken;

		// Token: 0x04000324 RID: 804
		private string _authToken;

		// Token: 0x04000325 RID: 805
		private List<string> _friendList;
	}
}
