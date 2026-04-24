using System;
using Modules.Contexts.Home.Friends.Scripts;
using Modules.Contexts.Home.Friends.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI
{
	// Token: 0x02000759 RID: 1881
	public class AddFriendView : MonoBehaviour
	{
		// Token: 0x06003B31 RID: 15153 RVA: 0x000138A7 File Offset: 0x00011AA7
		public void Initialize()
		{
		}

		// Token: 0x06003B32 RID: 15154 RVA: 0x000138A9 File Offset: 0x00011AA9
		public void Dispose()
		{
		}

		// Token: 0x06003B33 RID: 15155 RVA: 0x000138AB File Offset: 0x00011AAB
		public void Show()
		{
		}

		// Token: 0x06003B34 RID: 15156 RVA: 0x000138AD File Offset: 0x00011AAD
		public void Hide()
		{
		}

		// Token: 0x06003B35 RID: 15157 RVA: 0x000138AF File Offset: 0x00011AAF
		private void OnInviteButtonSelected()
		{
		}

		// Token: 0x06003B36 RID: 15158 RVA: 0x000138B1 File Offset: 0x00011AB1
		private void OnFindButtonSelected()
		{
		}

		// Token: 0x06003B37 RID: 15159 RVA: 0x000138B3 File Offset: 0x00011AB3
		private void OnFriendRequestSent(string userId)
		{
		}

		// Token: 0x06003B38 RID: 15160 RVA: 0x000138B5 File Offset: 0x00011AB5
		private void OnFriendSuggestionDismissed(FriendSuggestionViewModel vm)
		{
		}

		// Token: 0x06003B39 RID: 15161 RVA: 0x000138B7 File Offset: 0x00011AB7
		private void UpdateView()
		{
		}

		// Token: 0x040021F1 RID: 8689
		[SerializeField]
		private Button _inviteButton;

		// Token: 0x040021F2 RID: 8690
		[SerializeField]
		private Button _findButton;

		// Token: 0x040021F3 RID: 8691
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x040021F4 RID: 8692
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x040021F5 RID: 8693
		[SerializeField]
		private FriendsScrollViewAdapter _scrollViewAdapter;

		// Token: 0x040021F6 RID: 8694
		private bool _isVisible;

		// Token: 0x040021F7 RID: 8695
		private FriendsService _friendsService;
	}
}
