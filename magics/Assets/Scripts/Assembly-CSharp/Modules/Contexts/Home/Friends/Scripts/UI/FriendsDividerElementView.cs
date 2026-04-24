using System;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Friends.Scripts.UI
{
	// Token: 0x02000A05 RID: 2565
	public class FriendsDividerElementView : FriendsElementViewBase
	{
		// Token: 0x1700104F RID: 4175
		// (get) Token: 0x06005692 RID: 22162 RVA: 0x0002A3CC File Offset: 0x000285CC
		public override Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x06005693 RID: 22163 RVA: 0x0001C5CD File Offset: 0x0001A7CD
		public override void Initialize()
		{
		}

		// Token: 0x06005694 RID: 22164 RVA: 0x0001C5CF File Offset: 0x0001A7CF
		public override void SetViewModel(IFriendScrollElementViewModel viewModel)
		{
		}

		// Token: 0x04003193 RID: 12691
		[SerializeField]
		private BasicUIElement _uiElement;
	}
}
