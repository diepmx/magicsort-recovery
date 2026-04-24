using System;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.Friends.Scripts.UI
{
	// Token: 0x02000A10 RID: 2576
	public class FriendSuggestionElementView : FriendsElementViewBase
	{
		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x060056DE RID: 22238 RVA: 0x0002A474 File Offset: 0x00028674
		public override Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x060056DF RID: 22239 RVA: 0x0001C6AE File Offset: 0x0001A8AE
		public override void Initialize()
		{
		}

		// Token: 0x060056E0 RID: 22240 RVA: 0x0001C6B0 File Offset: 0x0001A8B0
		public override void SetViewModel(IFriendScrollElementViewModel viewModel)
		{
		}

		// Token: 0x060056E1 RID: 22241 RVA: 0x0001C6B2 File Offset: 0x0001A8B2
		private void OnEnable()
		{
		}

		// Token: 0x060056E2 RID: 22242 RVA: 0x0001C6B4 File Offset: 0x0001A8B4
		private void OnDisable()
		{
		}

		// Token: 0x060056E3 RID: 22243 RVA: 0x0001C6B6 File Offset: 0x0001A8B6
		private void OnAcceptButtonSelected()
		{
		}

		// Token: 0x060056E4 RID: 22244 RVA: 0x0001C6B8 File Offset: 0x0001A8B8
		private void OnRejectButtonSelected()
		{
		}

		// Token: 0x040031B8 RID: 12728
		[SerializeField]
		private Button _acceptButton;

		// Token: 0x040031B9 RID: 12729
		[SerializeField]
		private Button _rejectButton;

		// Token: 0x040031BA RID: 12730
		[SerializeField]
		private UserProfileView _userProfileView;

		// Token: 0x040031BB RID: 12731
		[SerializeField]
		private BasicUIElement _uiElement;

		// Token: 0x040031BC RID: 12732
		private FriendSuggestionViewModel _viewModel;

		// Token: 0x040031BD RID: 12733
		private FriendsService _friendsService;
	}
}
