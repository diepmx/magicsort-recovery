using System;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.Friends.Scripts.UI
{
	// Token: 0x02000A0B RID: 2571
	public class FriendsRequestElementView : FriendsElementViewBase
	{
		// Token: 0x17001053 RID: 4179
		// (get) Token: 0x060056BD RID: 22205 RVA: 0x0002A3FC File Offset: 0x000285FC
		public override Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x060056BE RID: 22206 RVA: 0x0001C652 File Offset: 0x0001A852
		public override void Initialize()
		{
		}

		// Token: 0x060056BF RID: 22207 RVA: 0x0001C654 File Offset: 0x0001A854
		public override void SetViewModel(IFriendScrollElementViewModel viewModel)
		{
		}

		// Token: 0x060056C0 RID: 22208 RVA: 0x0001C656 File Offset: 0x0001A856
		private void OnEnable()
		{
		}

		// Token: 0x060056C1 RID: 22209 RVA: 0x0001C658 File Offset: 0x0001A858
		private void OnDisable()
		{
		}

		// Token: 0x060056C2 RID: 22210 RVA: 0x0001C65A File Offset: 0x0001A85A
		private void OnAcceptButtonSelected()
		{
		}

		// Token: 0x060056C3 RID: 22211 RVA: 0x0001C65C File Offset: 0x0001A85C
		private void OnRejectButtonSelected()
		{
		}

		// Token: 0x040031AE RID: 12718
		[SerializeField]
		private Button _acceptButton;

		// Token: 0x040031AF RID: 12719
		[SerializeField]
		private Button _rejectButton;

		// Token: 0x040031B0 RID: 12720
		[SerializeField]
		private UserProfileView _userProfileView;

		// Token: 0x040031B1 RID: 12721
		[SerializeField]
		private BasicUIElement _uiElement;

		// Token: 0x040031B2 RID: 12722
		private FriendRequestElementViewModel _viewModel;
	}
}
