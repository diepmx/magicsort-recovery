using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.DailyReward.Scripts.Commands
{
	// Token: 0x02000A62 RID: 2658
	public class TryShowDailyRewardBulkGiveAnimationCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17001105 RID: 4357
		// (get) Token: 0x06005A27 RID: 23079 RVA: 0x0001D825 File Offset: 0x0001BA25
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001106 RID: 4358
		// (get) Token: 0x06005A28 RID: 23080 RVA: 0x0001D828 File Offset: 0x0001BA28
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001107 RID: 4359
		// (get) Token: 0x06005A29 RID: 23081 RVA: 0x0001D82B File Offset: 0x0001BA2B
		// (set) Token: 0x06005A2A RID: 23082 RVA: 0x0001D833 File Offset: 0x0001BA33
		public bool IsShowed { get; private set; }

		// Token: 0x06005A2B RID: 23083 RVA: 0x0001D83C File Offset: 0x0001BA3C
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06005A2C RID: 23084 RVA: 0x0001D83E File Offset: 0x0001BA3E
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06005A2D RID: 23085 RVA: 0x0001D841 File Offset: 0x0001BA41
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06005A2E RID: 23086 RVA: 0x0001D844 File Offset: 0x0001BA44
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06005A2F RID: 23087 RVA: 0x0001D847 File Offset: 0x0001BA47
		public void Dispose()
		{
		}
	}
}
