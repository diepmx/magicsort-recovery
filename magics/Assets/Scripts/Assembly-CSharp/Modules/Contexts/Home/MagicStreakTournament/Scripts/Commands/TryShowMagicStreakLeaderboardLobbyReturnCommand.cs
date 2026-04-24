using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Contexts.Home.MagicStreakTournament.Scripts.UI;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.Commands
{
	// Token: 0x020008BD RID: 2237
	public class TryShowMagicStreakLeaderboardLobbyReturnCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x060048C1 RID: 18625 RVA: 0x00017B6E File Offset: 0x00015D6E
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x060048C2 RID: 18626 RVA: 0x00017B71 File Offset: 0x00015D71
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x060048C3 RID: 18627 RVA: 0x00017B74 File Offset: 0x00015D74
		// (set) Token: 0x060048C4 RID: 18628 RVA: 0x00017B7C File Offset: 0x00015D7C
		public bool IsShowed { get; private set; }

		// Token: 0x060048C5 RID: 18629 RVA: 0x00017B85 File Offset: 0x00015D85
		public TryShowMagicStreakLeaderboardLobbyReturnCommand(ReturnToHomeSequenceService returnHomeService)
		{
		}

		// Token: 0x060048C6 RID: 18630 RVA: 0x00017B8D File Offset: 0x00015D8D
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x060048C7 RID: 18631 RVA: 0x00017B8F File Offset: 0x00015D8F
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x060048C8 RID: 18632 RVA: 0x00029FC4 File Offset: 0x000281C4
		private MagicStreakTournamentPopupImpressionSource GetImpressionSource()
		{
			return MagicStreakTournamentPopupImpressionSource.LobbyIcon;
		}

		// Token: 0x060048C9 RID: 18633 RVA: 0x00017B92 File Offset: 0x00015D92
		public void Dispose()
		{
		}

		// Token: 0x060048CA RID: 18634 RVA: 0x00017B94 File Offset: 0x00015D94
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x060048CB RID: 18635 RVA: 0x00017B97 File Offset: 0x00015D97
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x040029D7 RID: 10711
		private readonly ReturnToHomeSequenceService _returnHomeService;
	}
}
