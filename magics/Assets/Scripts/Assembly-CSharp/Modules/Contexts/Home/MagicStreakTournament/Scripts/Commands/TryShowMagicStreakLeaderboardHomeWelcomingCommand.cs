using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Contexts.Home.MagicStreakTournament.Scripts.UI;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.Commands
{
	// Token: 0x020008BC RID: 2236
	public class TryShowMagicStreakLeaderboardHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x060048B7 RID: 18615 RVA: 0x00017B45 File Offset: 0x00015D45
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x060048B8 RID: 18616 RVA: 0x00017B48 File Offset: 0x00015D48
		// (set) Token: 0x060048B9 RID: 18617 RVA: 0x00017B50 File Offset: 0x00015D50
		public bool IsShowed { get; private set; }

		// Token: 0x060048BA RID: 18618 RVA: 0x00017B59 File Offset: 0x00015D59
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x060048BB RID: 18619 RVA: 0x00029FAC File Offset: 0x000281AC
		private MagicStreakTournamentPopupImpressionSource GetImpressionSource()
		{
			return MagicStreakTournamentPopupImpressionSource.LobbyIcon;
		}

		// Token: 0x060048BC RID: 18620 RVA: 0x00017B5C File Offset: 0x00015D5C
		public void Dispose()
		{
		}

		// Token: 0x060048BD RID: 18621 RVA: 0x00017B5E File Offset: 0x00015D5E
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x060048BE RID: 18622 RVA: 0x00017B60 File Offset: 0x00015D60
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x060048BF RID: 18623 RVA: 0x00017B63 File Offset: 0x00015D63
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}
	}
}
