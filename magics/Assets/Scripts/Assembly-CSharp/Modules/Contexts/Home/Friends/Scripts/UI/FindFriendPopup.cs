using System;
using System.Threading.Tasks;
using EasyButtons;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Infrastructure.Social;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.NativeKeyboard;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Friends.Scripts.UI
{
	// Token: 0x02000A04 RID: 2564
	public class FindFriendPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x0600567F RID: 22143 RVA: 0x0001C59E File Offset: 0x0001A79E
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06005680 RID: 22144 RVA: 0x0001C5A0 File Offset: 0x0001A7A0
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005681 RID: 22145 RVA: 0x0001C5A3 File Offset: 0x0001A7A3
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005682 RID: 22146 RVA: 0x0001C5A6 File Offset: 0x0001A7A6
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06005683 RID: 22147 RVA: 0x0001C5A9 File Offset: 0x0001A7A9
		private void Initialize()
		{
		}

		// Token: 0x06005684 RID: 22148 RVA: 0x0001C5AB File Offset: 0x0001A7AB
		private void Dispose()
		{
		}

		// Token: 0x06005685 RID: 22149 RVA: 0x0001C5AD File Offset: 0x0001A7AD
		private void OnSearchButtonSelected()
		{
		}

		// Token: 0x06005686 RID: 22150 RVA: 0x0001C5AF File Offset: 0x0001A7AF
		private void OnCopyButtonSelected()
		{
		}

		// Token: 0x06005687 RID: 22151 RVA: 0x0001C5B1 File Offset: 0x0001A7B1
		private void OnInputButtonSelected()
		{
		}

		// Token: 0x06005688 RID: 22152 RVA: 0x0001C5B3 File Offset: 0x0001A7B3
		private void OnInputCanceled(string obj)
		{
		}

		// Token: 0x06005689 RID: 22153 RVA: 0x0001C5B5 File Offset: 0x0001A7B5
		private void OnInputChanged(string keyword)
		{
		}

		// Token: 0x0600568A RID: 22154 RVA: 0x0001C5B7 File Offset: 0x0001A7B7
		private void OnInputSubmitted(string keyword)
		{
		}

		// Token: 0x0600568B RID: 22155 RVA: 0x0001C5B9 File Offset: 0x0001A7B9
		private void OnAddButtonSelected()
		{
		}

		// Token: 0x0600568C RID: 22156 RVA: 0x0001C5BB File Offset: 0x0001A7BB
		private void OnClearInputButtonSelected()
		{
		}

		// Token: 0x0600568D RID: 22157 RVA: 0x0001C5BD File Offset: 0x0001A7BD
		private void OnInviteButtonSelected()
		{
		}

		// Token: 0x0600568E RID: 22158 RVA: 0x0001C5BF File Offset: 0x0001A7BF
		private void OnAddedButtonSelected()
		{
		}

		// Token: 0x0600568F RID: 22159 RVA: 0x0001C5C1 File Offset: 0x0001A7C1
		private void OnPendingButtonSelected()
		{
		}

		// Token: 0x06005690 RID: 22160 RVA: 0x0001C5C3 File Offset: 0x0001A7C3
		[Button]
		private void InputDebug(string searchKey)
		{
		}

		// Token: 0x0400317E RID: 12670
		[SerializeField]
		private Button _searchButton;

		// Token: 0x0400317F RID: 12671
		[SerializeField]
		private Button _copyIdButton;

		// Token: 0x04003180 RID: 12672
		[SerializeField]
		private Button _inputButton;

		// Token: 0x04003181 RID: 12673
		[SerializeField]
		private Button _clearInputButton;

		// Token: 0x04003182 RID: 12674
		[SerializeField]
		private Button _inviteButton;

		// Token: 0x04003183 RID: 12675
		[SerializeField]
		private Button _pendingButton;

		// Token: 0x04003184 RID: 12676
		[SerializeField]
		private Button _addedButton;

		// Token: 0x04003185 RID: 12677
		[SerializeField]
		private TMP_Text _publicId;

		// Token: 0x04003186 RID: 12678
		[SerializeField]
		private TMP_Text _searchText;

		// Token: 0x04003187 RID: 12679
		[SerializeField]
		private GameObject _searchResultContainer;

		// Token: 0x04003188 RID: 12680
		[SerializeField]
		private Button _addButton;

		// Token: 0x04003189 RID: 12681
		[SerializeField]
		private UserProfileView _userProfileView;

		// Token: 0x0400318A RID: 12682
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x0400318B RID: 12683
		[SerializeField]
		private ProfileFrameView _profileFrameView;

		// Token: 0x0400318C RID: 12684
		private FriendsService _friendsService;

		// Token: 0x0400318D RID: 12685
		private IPlayerService _playerService;

		// Token: 0x0400318E RID: 12686
		private KeyboardService _keyboardService;

		// Token: 0x0400318F RID: 12687
		private ReferralService _referralService;

		// Token: 0x04003190 RID: 12688
		private string _searchTerm;

		// Token: 0x04003191 RID: 12689
		private FriendUserViewModel _friendUserViewModel;

		// Token: 0x04003192 RID: 12690
		private const int _maxSearchTermLength = 11;
	}
}
