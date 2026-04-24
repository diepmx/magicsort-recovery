using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Inventory.Scripts;

namespace Modules.Contexts.Home.Teams.Scripts.UI.Commands
{
	// Token: 0x02000597 RID: 1431
	public class CreateTeamCommand : TeamsCommandBase
	{
		// Token: 0x06002B32 RID: 11058 RVA: 0x0000E5F3 File Offset: 0x0000C7F3
		public CreateTeamCommand(TeamCreateRequestModel request)
		{
		}

		// Token: 0x06002B33 RID: 11059 RVA: 0x0000E5FB File Offset: 0x0000C7FB
		public override Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002B34 RID: 11060 RVA: 0x0000E5FE File Offset: 0x0000C7FE
		public override void Dispose()
		{
		}

		// Token: 0x040017B2 RID: 6066
		private readonly TeamCreateRequestModel _request;

		// Token: 0x040017B3 RID: 6067
		private readonly TeamsService _teamsService;

		// Token: 0x040017B4 RID: 6068
		private readonly InventoryService _inventoryService;
	}
}
