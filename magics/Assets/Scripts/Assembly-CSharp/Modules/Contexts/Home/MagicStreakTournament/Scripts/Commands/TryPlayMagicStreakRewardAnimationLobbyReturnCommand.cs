using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.Commands
{
	// Token: 0x020008BB RID: 2235
	public class TryPlayMagicStreakRewardAnimationLobbyReturnCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x060048AD RID: 18605 RVA: 0x00017B19 File Offset: 0x00015D19
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x060048AE RID: 18606 RVA: 0x00017B1C File Offset: 0x00015D1C
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x060048AF RID: 18607 RVA: 0x00017B1F File Offset: 0x00015D1F
		// (set) Token: 0x060048B0 RID: 18608 RVA: 0x00017B27 File Offset: 0x00015D27
		public bool IsShowed { get; private set; }

		// Token: 0x060048B1 RID: 18609 RVA: 0x00017B30 File Offset: 0x00015D30
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x060048B2 RID: 18610 RVA: 0x00017B32 File Offset: 0x00015D32
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x060048B3 RID: 18611 RVA: 0x00017B35 File Offset: 0x00015D35
		public void Dispose()
		{
		}

		// Token: 0x060048B4 RID: 18612 RVA: 0x00017B37 File Offset: 0x00015D37
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x060048B5 RID: 18613 RVA: 0x00017B3A File Offset: 0x00015D3A
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}
	}
}
