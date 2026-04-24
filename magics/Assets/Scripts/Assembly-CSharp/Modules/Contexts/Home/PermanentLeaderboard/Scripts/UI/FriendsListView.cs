using System;
using Modules.Contexts.Home.Friends.Scripts;
using Modules.Contexts.Home.Friends.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI
{
	// Token: 0x0200075C RID: 1884
	public class FriendsListView : MonoBehaviour
	{
		// Token: 0x06003B4C RID: 15180 RVA: 0x000138EF File Offset: 0x00011AEF
		public void Initialize()
		{
		}

		// Token: 0x06003B4D RID: 15181 RVA: 0x000138F1 File Offset: 0x00011AF1
		public void Dispose()
		{
		}

		// Token: 0x06003B4E RID: 15182 RVA: 0x000138F3 File Offset: 0x00011AF3
		public void Show()
		{
		}

		// Token: 0x06003B4F RID: 15183 RVA: 0x000138F5 File Offset: 0x00011AF5
		public void Hide()
		{
		}

		// Token: 0x06003B50 RID: 15184 RVA: 0x000138F7 File Offset: 0x00011AF7
		private void UpdateView()
		{
		}

		// Token: 0x06003B51 RID: 15185 RVA: 0x000138F9 File Offset: 0x00011AF9
		private void OnFacebookStateChanged()
		{
		}

		// Token: 0x06003B52 RID: 15186 RVA: 0x000138FB File Offset: 0x00011AFB
		private void OnFriendAdded(FriendElementViewModel friendViewModel)
		{
		}

		// Token: 0x06003B53 RID: 15187 RVA: 0x000138FD File Offset: 0x00011AFD
		private int GetNewFriendIndex(FriendElementViewModel friendVm)
		{
			return 0;
		}

		// Token: 0x06003B54 RID: 15188 RVA: 0x00013900 File Offset: 0x00011B00
		private void OnFriendRequestRemoved(FriendRequestElementViewModel requestViewModel)
		{
		}

		// Token: 0x06003B55 RID: 15189 RVA: 0x00013902 File Offset: 0x00011B02
		private void OnFriendRemoved(FriendElementViewModel friendViewModel)
		{
		}

		// Token: 0x06003B56 RID: 15190 RVA: 0x00013904 File Offset: 0x00011B04
		private bool CheckContentIsEmpty()
		{
			return false;
		}

		// Token: 0x0400220E RID: 8718
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x0400220F RID: 8719
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x04002210 RID: 8720
		[SerializeField]
		private FriendsScrollViewAdapter _scrollViewAdapter;

		// Token: 0x04002211 RID: 8721
		[SerializeField]
		private GameObject _connectWithFb;

		// Token: 0x04002212 RID: 8722
		[SerializeField]
		private GameObject _exclamationContainer;

		// Token: 0x04002213 RID: 8723
		private FriendsService _friendsService;

		// Token: 0x04002214 RID: 8724
		private bool _isVisible;
	}
}
