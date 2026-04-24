using System;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Friends.Scripts.UI
{
	// Token: 0x02000A0F RID: 2575
	public class FriendsSuggestTitleElementView : FriendsElementViewBase
	{
		// Token: 0x17001057 RID: 4183
		// (get) Token: 0x060056DA RID: 22234 RVA: 0x0002A45C File Offset: 0x0002865C
		public override Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x060056DB RID: 22235 RVA: 0x0001C6A2 File Offset: 0x0001A8A2
		public override void Initialize()
		{
		}

		// Token: 0x060056DC RID: 22236 RVA: 0x0001C6A4 File Offset: 0x0001A8A4
		public override void SetViewModel(IFriendScrollElementViewModel viewModel)
		{
		}

		// Token: 0x040031B7 RID: 12727
		[SerializeField]
		private BasicUIElement _uiElement;
	}
}
