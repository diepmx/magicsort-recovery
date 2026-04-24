using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.TeamArena.Commands
{
	// Token: 0x02000617 RID: 1559
	public class TryShowTeamArenaEventCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06002ECE RID: 11982 RVA: 0x0000F74F File Offset: 0x0000D94F
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06002ECF RID: 11983 RVA: 0x0000F752 File Offset: 0x0000D952
		// (set) Token: 0x06002ED0 RID: 11984 RVA: 0x0000F75A File Offset: 0x0000D95A
		public bool IsShowed { get; private set; }

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06002ED1 RID: 11985 RVA: 0x0000F763 File Offset: 0x0000D963
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002ED2 RID: 11986 RVA: 0x0000F766 File Offset: 0x0000D966
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06002ED3 RID: 11987 RVA: 0x0000F768 File Offset: 0x0000D968
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002ED4 RID: 11988 RVA: 0x0000F76B File Offset: 0x0000D96B
		public void Dispose()
		{
		}

		// Token: 0x06002ED5 RID: 11989 RVA: 0x0000F76D File Offset: 0x0000D96D
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06002ED6 RID: 11990 RVA: 0x0000F770 File Offset: 0x0000D970
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x04001A8C RID: 6796
		private TeamArenaService _teamArenaService;
	}
}
