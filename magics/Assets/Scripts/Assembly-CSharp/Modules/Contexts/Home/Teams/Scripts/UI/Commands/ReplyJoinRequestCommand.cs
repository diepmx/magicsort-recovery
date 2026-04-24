using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Teams.Scripts.UI.Commands
{
	// Token: 0x0200059D RID: 1437
	public class ReplyJoinRequestCommand : TeamsCommandBase
	{
		// Token: 0x06002B48 RID: 11080 RVA: 0x0000E64C File Offset: 0x0000C84C
		public ReplyJoinRequestCommand(string requestId, bool accepted)
		{
		}

		// Token: 0x06002B49 RID: 11081 RVA: 0x0000E654 File Offset: 0x0000C854
		public override Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002B4A RID: 11082 RVA: 0x0000E657 File Offset: 0x0000C857
		public override void Dispose()
		{
		}

		// Token: 0x040017C3 RID: 6083
		private string _requestId;

		// Token: 0x040017C4 RID: 6084
		private bool _accepted;

		// Token: 0x040017C5 RID: 6085
		private TeamsService _teamsService;

		// Token: 0x040017C6 RID: 6086
		private IPopUpService _popUpService;
	}
}
