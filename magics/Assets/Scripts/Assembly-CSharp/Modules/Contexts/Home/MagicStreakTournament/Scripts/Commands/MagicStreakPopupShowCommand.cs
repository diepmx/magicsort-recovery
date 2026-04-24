using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.MagicStreakTournament.Scripts.UI;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.Commands
{
	// Token: 0x020008BA RID: 2234
	public class MagicStreakPopupShowCommand : ICommand
	{
		// Token: 0x060048AA RID: 18602 RVA: 0x00017B0C File Offset: 0x00015D0C
		public MagicStreakPopupShowCommand(MagicStreakTournamentPopupImpressionSource impressionSource)
		{
		}

		// Token: 0x060048AB RID: 18603 RVA: 0x00017B14 File Offset: 0x00015D14
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x060048AC RID: 18604 RVA: 0x00017B17 File Offset: 0x00015D17
		public void Dispose()
		{
		}

		// Token: 0x040029D3 RID: 10707
		private MagicStreakTournamentPopupImpressionSource _impressionSource;
	}
}
