using System;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Friends.Scripts.UI
{
	// Token: 0x02000A0C RID: 2572
	public class FriendsRequestsTitleElementView : FriendsElementViewBase
	{
		// Token: 0x17001054 RID: 4180
		// (get) Token: 0x060056C5 RID: 22213 RVA: 0x0002A414 File Offset: 0x00028614
		public override Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x060056C6 RID: 22214 RVA: 0x0001C666 File Offset: 0x0001A866
		public override void Initialize()
		{
		}

		// Token: 0x060056C7 RID: 22215 RVA: 0x0001C668 File Offset: 0x0001A868
		public override void SetViewModel(IFriendScrollElementViewModel viewModel)
		{
		}

		// Token: 0x040031B3 RID: 12723
		[SerializeField]
		private BasicUIElement _uiElement;
	}
}
