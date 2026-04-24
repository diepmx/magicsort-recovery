using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.TeamQuest.Scripts.UI;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.TeamQuest.Scripts.Commands
{
	// Token: 0x020005D4 RID: 1492
	public class OpenTeamQuestPopUpCommand : ICommand
	{
		// Token: 0x06002D15 RID: 11541 RVA: 0x0000EFA6 File Offset: 0x0000D1A6
		public OpenTeamQuestPopUpCommand(TeamQuestPopUpImpressionSource source)
		{
		}

		// Token: 0x06002D16 RID: 11542 RVA: 0x0000EFAE File Offset: 0x0000D1AE
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002D17 RID: 11543 RVA: 0x0000EFB1 File Offset: 0x0000D1B1
		public void Dispose()
		{
		}

		// Token: 0x0400190C RID: 6412
		private readonly TeamQuestPopUpImpressionSource _source;

		// Token: 0x0400190D RID: 6413
		private bool _showedJoinPopup;
	}
}
