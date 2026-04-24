using System;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Friends.Scripts.UI
{
	// Token: 0x02000A07 RID: 2567
	public class FriendsFriendElementView : FriendsElementViewBase
	{
		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x0600569C RID: 22172 RVA: 0x0002A3E4 File Offset: 0x000285E4
		public override Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x0600569D RID: 22173 RVA: 0x0001C5F4 File Offset: 0x0001A7F4
		public override void Initialize()
		{
		}

		// Token: 0x0600569E RID: 22174 RVA: 0x0001C5F6 File Offset: 0x0001A7F6
		public override void SetViewModel(IFriendScrollElementViewModel viewModel)
		{
		}

		// Token: 0x04003195 RID: 12693
		[SerializeField]
		private UserProfileView _userProfileView;

		// Token: 0x04003196 RID: 12694
		[SerializeField]
		private BasicUIElement _uiElement;

		// Token: 0x04003197 RID: 12695
		[SerializeField]
		private TMP_Text _progressText;

		// Token: 0x04003198 RID: 12696
		[SerializeField]
		private RankView _rankView;

		// Token: 0x04003199 RID: 12697
		private FriendElementViewModel _viewModel;
	}
}
