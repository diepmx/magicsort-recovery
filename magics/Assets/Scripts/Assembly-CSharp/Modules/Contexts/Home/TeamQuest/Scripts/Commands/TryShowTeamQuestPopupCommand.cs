using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.TeamQuest.Scripts.Commands
{
	// Token: 0x020005D6 RID: 1494
	public class TryShowTeamQuestPopupCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06002D22 RID: 11554 RVA: 0x0000EFDF File Offset: 0x0000D1DF
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06002D23 RID: 11555 RVA: 0x0000EFE2 File Offset: 0x0000D1E2
		// (set) Token: 0x06002D24 RID: 11556 RVA: 0x0000EFEA File Offset: 0x0000D1EA
		public bool IsShowed { get; private set; }

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06002D25 RID: 11557 RVA: 0x0000EFF3 File Offset: 0x0000D1F3
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002D26 RID: 11558 RVA: 0x0000EFF6 File Offset: 0x0000D1F6
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06002D27 RID: 11559 RVA: 0x0000EFF8 File Offset: 0x0000D1F8
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002D28 RID: 11560 RVA: 0x0000EFFB File Offset: 0x0000D1FB
		public void Dispose()
		{
		}

		// Token: 0x06002D29 RID: 11561 RVA: 0x0000EFFD File Offset: 0x0000D1FD
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06002D2A RID: 11562 RVA: 0x0000F000 File Offset: 0x0000D200
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x04001911 RID: 6417
		private TeamQuestService _teamQuestService;
	}
}
