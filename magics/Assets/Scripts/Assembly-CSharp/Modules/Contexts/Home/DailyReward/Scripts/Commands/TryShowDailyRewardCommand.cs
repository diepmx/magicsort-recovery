using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.DailyReward.Scripts.Commands
{
	// Token: 0x02000A64 RID: 2660
	public class TryShowDailyRewardCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x1700110B RID: 4363
		// (get) Token: 0x06005A3B RID: 23099 RVA: 0x0001D87D File Offset: 0x0001BA7D
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700110C RID: 4364
		// (get) Token: 0x06005A3C RID: 23100 RVA: 0x0001D880 File Offset: 0x0001BA80
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700110D RID: 4365
		// (get) Token: 0x06005A3D RID: 23101 RVA: 0x0001D883 File Offset: 0x0001BA83
		// (set) Token: 0x06005A3E RID: 23102 RVA: 0x0001D88B File Offset: 0x0001BA8B
		public bool IsShowed { get; private set; }

		// Token: 0x06005A3F RID: 23103 RVA: 0x0001D894 File Offset: 0x0001BA94
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06005A40 RID: 23104 RVA: 0x0001D896 File Offset: 0x0001BA96
		public void Dispose()
		{
		}

		// Token: 0x06005A41 RID: 23105 RVA: 0x0001D898 File Offset: 0x0001BA98
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06005A42 RID: 23106 RVA: 0x0001D89B File Offset: 0x0001BA9B
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06005A43 RID: 23107 RVA: 0x0001D89E File Offset: 0x0001BA9E
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x040033B5 RID: 13237
		private DailyRewardService _dailyRewardService;
	}
}
