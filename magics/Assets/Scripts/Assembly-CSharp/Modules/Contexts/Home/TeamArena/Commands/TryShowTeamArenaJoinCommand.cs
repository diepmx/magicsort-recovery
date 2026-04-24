using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.TeamArena.Commands
{
	// Token: 0x02000618 RID: 1560
	public class TryShowTeamArenaJoinCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06002ED8 RID: 11992 RVA: 0x0000F77B File Offset: 0x0000D97B
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x06002ED9 RID: 11993 RVA: 0x0000F77E File Offset: 0x0000D97E
		// (set) Token: 0x06002EDA RID: 11994 RVA: 0x0000F786 File Offset: 0x0000D986
		public bool IsShowed { get; private set; }

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06002EDB RID: 11995 RVA: 0x0000F78F File Offset: 0x0000D98F
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002EDC RID: 11996 RVA: 0x0000F792 File Offset: 0x0000D992
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06002EDD RID: 11997 RVA: 0x0000F794 File Offset: 0x0000D994
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06002EDE RID: 11998 RVA: 0x0000F797 File Offset: 0x0000D997
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002EDF RID: 11999 RVA: 0x0000F79A File Offset: 0x0000D99A
		public void Dispose()
		{
		}

		// Token: 0x06002EE0 RID: 12000 RVA: 0x0000F79C File Offset: 0x0000D99C
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x04001A8E RID: 6798
		private TeamArenaService _teamArenaService;
	}
}
