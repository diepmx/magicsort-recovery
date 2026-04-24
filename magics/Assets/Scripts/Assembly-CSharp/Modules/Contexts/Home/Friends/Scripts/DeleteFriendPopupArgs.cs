using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Friends.Scripts
{
	// Token: 0x020009D4 RID: 2516
	public class DeleteFriendPopupArgs : PopUpArguments
	{
		// Token: 0x040030EF RID: 12527
		public FriendElementViewModel FriendVm;

		// Token: 0x040030F0 RID: 12528
		public TaskCompletionSource<bool> Tcs;
	}
}
