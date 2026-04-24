using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Friends.Scripts.Commands
{
	// Token: 0x02000A11 RID: 2577
	public class DeleteFriendCommand : ICommand
	{
		// Token: 0x060056E6 RID: 22246 RVA: 0x0001C6C2 File Offset: 0x0001A8C2
		public DeleteFriendCommand(string friendPublicId, TaskCompletionSource<bool> deleteTcs)
		{
		}

		// Token: 0x060056E7 RID: 22247 RVA: 0x0001C6CA File Offset: 0x0001A8CA
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x060056E8 RID: 22248 RVA: 0x0001C6CD File Offset: 0x0001A8CD
		public void Dispose()
		{
		}

		// Token: 0x040031BE RID: 12734
		private readonly string _friendPublicId;

		// Token: 0x040031BF RID: 12735
		private readonly FriendsService _friendsService;

		// Token: 0x040031C0 RID: 12736
		private readonly IPopUpService _popUpService;

		// Token: 0x040031C1 RID: 12737
		private readonly TaskCompletionSource<bool> _deleteTcs;
	}
}
