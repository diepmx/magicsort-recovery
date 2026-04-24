using System;
using System.Collections.Generic;
using Modules.Contexts.Home.Friends.Scripts;
using Modules.Contexts.Home.Friends.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI
{
	// Token: 0x0200075A RID: 1882
	public class FriendsLeaderboardController : MonoBehaviour
	{
		// Token: 0x06003B3B RID: 15163 RVA: 0x000138C1 File Offset: 0x00011AC1
		public void Initialize()
		{
		}

		// Token: 0x06003B3C RID: 15164 RVA: 0x000138C3 File Offset: 0x00011AC3
		public void Dispose()
		{
		}

		// Token: 0x06003B3D RID: 15165 RVA: 0x000138C5 File Offset: 0x00011AC5
		private void OnFriendsInitializationStarted()
		{
		}

		// Token: 0x06003B3E RID: 15166 RVA: 0x000138C7 File Offset: 0x00011AC7
		private void OnFriendsInitializationCompletedSignal()
		{
		}

		// Token: 0x06003B3F RID: 15167 RVA: 0x000138C9 File Offset: 0x00011AC9
		public void Show()
		{
		}

		// Token: 0x06003B40 RID: 15168 RVA: 0x000138CB File Offset: 0x00011ACB
		public void Hide()
		{
		}

		// Token: 0x06003B41 RID: 15169 RVA: 0x000138CD File Offset: 0x00011ACD
		private void OnSignInButtonSelected()
		{
		}

		// Token: 0x06003B42 RID: 15170 RVA: 0x000138CF File Offset: 0x00011ACF
		private void OnTabSelected(Tab selectedTab)
		{
		}

		// Token: 0x06003B43 RID: 15171 RVA: 0x000138D1 File Offset: 0x00011AD1
		private void ShowFriendsLeaderboard()
		{
		}

		// Token: 0x06003B44 RID: 15172 RVA: 0x000138D3 File Offset: 0x00011AD3
		private void ShowAddFriends()
		{
		}

		// Token: 0x06003B45 RID: 15173 RVA: 0x000138D5 File Offset: 0x00011AD5
		private void InitializeRewardContainer()
		{
		}

		// Token: 0x06003B46 RID: 15174 RVA: 0x000138D7 File Offset: 0x00011AD7
		private void OnApplicationFocus(bool hasFocus)
		{
		}

		// Token: 0x040021F8 RID: 8696
		[SerializeField]
		private List<Tab> _tabs;

		// Token: 0x040021F9 RID: 8697
		[SerializeField]
		private FriendsListView _friendsListView;

		// Token: 0x040021FA RID: 8698
		[SerializeField]
		private AddFriendView _addFriendView;

		// Token: 0x040021FB RID: 8699
		[SerializeField]
		private GameObject _enabledContainer;

		// Token: 0x040021FC RID: 8700
		[SerializeField]
		private GameObject _comingSoonContainer;

		// Token: 0x040021FD RID: 8701
		[SerializeField]
		private GameObject _noConnectionContainer;

		// Token: 0x040021FE RID: 8702
		[SerializeField]
		private GameObject _loadingContainer;

		// Token: 0x040021FF RID: 8703
		[SerializeField]
		private Button _facebookSignInButton;

		// Token: 0x04002200 RID: 8704
		[SerializeField]
		private GameObject _rewardContainer;

		// Token: 0x04002201 RID: 8705
		[SerializeField]
		private FacebookSignInRewardView _rewardView;

		// Token: 0x04002202 RID: 8706
		[SerializeField]
		private TMP_Text _facebookSignInRewardText;

		// Token: 0x04002203 RID: 8707
		[SerializeField]
		private RectTransform _signInTextContainer;

		// Token: 0x04002204 RID: 8708
		[SerializeField]
		private float _defaultWidth;

		// Token: 0x04002205 RID: 8709
		[SerializeField]
		private float _noRewardWidth;

		// Token: 0x04002206 RID: 8710
		[SerializeField]
		private FriendsLeaderboardNotificationController _notificationController;

		// Token: 0x04002207 RID: 8711
		private Tab _currentTab;

		// Token: 0x04002208 RID: 8712
		private FriendsService _friendsService;

		// Token: 0x04002209 RID: 8713
		private bool _isShowed;

		// Token: 0x0400220A RID: 8714
		private DateTime _lostFocus;
	}
}
