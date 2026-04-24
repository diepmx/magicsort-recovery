using System;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using UnityEngine;

namespace Modules.Contexts.Home.Friends.Scripts.UI
{
	// Token: 0x02000A06 RID: 2566
	public abstract class FriendsElementViewBase : BasicView
	{
		// Token: 0x17001050 RID: 4176
		// (get) Token: 0x06005696 RID: 22166 RVA: 0x0001C5D9 File Offset: 0x0001A7D9
		// (set) Token: 0x06005697 RID: 22167 RVA: 0x0001C5E1 File Offset: 0x0001A7E1
		public override int Id { get; set; }

		// Token: 0x17001051 RID: 4177
		// (get) Token: 0x06005698 RID: 22168
		public abstract Vector3 Size { get; }

		// Token: 0x06005699 RID: 22169
		public abstract void SetViewModel(IFriendScrollElementViewModel viewModel);

		// Token: 0x0600569A RID: 22170 RVA: 0x0001C5EA File Offset: 0x0001A7EA
		public override void Recycle()
		{
		}
	}
}
