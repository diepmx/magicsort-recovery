using System;
using Modules.Contexts.Home.Friends.Scripts;
using Modules.Contexts.Home.Profile.Commands;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.Profile.Scripts
{
	// Token: 0x0200073E RID: 1854
	public class FriendProfileController : MonoBehaviour
	{
		// Token: 0x06003A1E RID: 14878 RVA: 0x000132E0 File Offset: 0x000114E0
		public void Initialize(UserProfileModel profileModel, int popupSource)
		{
		}

		// Token: 0x06003A1F RID: 14879 RVA: 0x000132E2 File Offset: 0x000114E2
		private void UpdateView()
		{
		}

		// Token: 0x06003A20 RID: 14880 RVA: 0x000132E4 File Offset: 0x000114E4
		private void OnEnable()
		{
		}

		// Token: 0x06003A21 RID: 14881 RVA: 0x000132E6 File Offset: 0x000114E6
		private void OnDisable()
		{
		}

		// Token: 0x06003A22 RID: 14882 RVA: 0x000132E8 File Offset: 0x000114E8
		private void OnAddFriendButtonSelected()
		{
		}

		// Token: 0x06003A23 RID: 14883 RVA: 0x000132EA File Offset: 0x000114EA
		private void OnRemoveFriendSelected()
		{
		}

		// Token: 0x06003A24 RID: 14884 RVA: 0x000132EC File Offset: 0x000114EC
		private void OnFriendRequestAccepted()
		{
		}

		// Token: 0x06003A25 RID: 14885 RVA: 0x000132EE File Offset: 0x000114EE
		private FriendUserViewModel MapToFriendUser(UserProfileModel model)
		{
			return null;
		}

		// Token: 0x04002146 RID: 8518
		[SerializeField]
		private GameObject _addFriendContainer;

		// Token: 0x04002147 RID: 8519
		[SerializeField]
		private GameObject _removeFriendContainer;

		// Token: 0x04002148 RID: 8520
		[SerializeField]
		private GameObject _acceptFriendRequestContainer;

		// Token: 0x04002149 RID: 8521
		[SerializeField]
		private Button _addFriendButton;

		// Token: 0x0400214A RID: 8522
		[SerializeField]
		private Button _acceptRequestButton;

		// Token: 0x0400214B RID: 8523
		[SerializeField]
		private Button _removeFriendButton;

		// Token: 0x0400214C RID: 8524
		[SerializeField]
		private GameObject _pendingRequestsContainer;

		// Token: 0x0400214D RID: 8525
		private FriendsService _friendsService;

		// Token: 0x0400214E RID: 8526
		private int _popupSource;

		// Token: 0x0400214F RID: 8527
		private bool _isMyFriend;

		// Token: 0x04002150 RID: 8528
		private UserProfileModel _model;
	}
}
