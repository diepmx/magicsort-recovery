using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.Home.TowerWinStreak.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts
{
	// Token: 0x0200035E RID: 862
	public class TryShowTowerWinStreakCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06001291 RID: 4753 RVA: 0x00006B48 File Offset: 0x00004D48
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06001292 RID: 4754 RVA: 0x00006B4B File Offset: 0x00004D4B
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06001293 RID: 4755 RVA: 0x00006B4E File Offset: 0x00004D4E
		// (set) Token: 0x06001294 RID: 4756 RVA: 0x00006B56 File Offset: 0x00004D56
		public bool IsShowed { get; private set; }

		// Token: 0x06001295 RID: 4757 RVA: 0x00006B5F File Offset: 0x00004D5F
		public TryShowTowerWinStreakCommand(ReturnToHomeSequenceService returnHomeService)
		{
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x00006B67 File Offset: 0x00004D67
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06001297 RID: 4759 RVA: 0x00006B69 File Offset: 0x00004D69
		public void Dispose()
		{
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x00006B6B File Offset: 0x00004D6B
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x00006B6E File Offset: 0x00004D6E
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x00006B71 File Offset: 0x00004D71
		private bool ShouldOpenAutomaticallyOnLobbyReturn(out TowerWinStreakSource towerWinStreakSource)
		{
			towerWinStreakSource = TowerWinStreakSource.None;
			return false;
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x00006B7B File Offset: 0x00004D7B
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x04000A1D RID: 2589
		private readonly ReturnToHomeSequenceService _returnHomeService;
	}
}
