using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.TeamQuest.Scripts.Commands
{
	// Token: 0x020005D5 RID: 1493
	public class TryShowTeamQuestJoinCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06002D18 RID: 11544 RVA: 0x0000EFB3 File Offset: 0x0000D1B3
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06002D19 RID: 11545 RVA: 0x0000EFB6 File Offset: 0x0000D1B6
		// (set) Token: 0x06002D1A RID: 11546 RVA: 0x0000EFBE File Offset: 0x0000D1BE
		public bool IsShowed { get; private set; }

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06002D1B RID: 11547 RVA: 0x0000EFC7 File Offset: 0x0000D1C7
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002D1C RID: 11548 RVA: 0x0000EFCA File Offset: 0x0000D1CA
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06002D1D RID: 11549 RVA: 0x0000EFCC File Offset: 0x0000D1CC
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06002D1E RID: 11550 RVA: 0x0000EFCF File Offset: 0x0000D1CF
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002D1F RID: 11551 RVA: 0x0000EFD2 File Offset: 0x0000D1D2
		public void Dispose()
		{
		}

		// Token: 0x06002D20 RID: 11552 RVA: 0x0000EFD4 File Offset: 0x0000D1D4
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x0400190F RID: 6415
		private TeamQuestService _teamQuestService;
	}
}
