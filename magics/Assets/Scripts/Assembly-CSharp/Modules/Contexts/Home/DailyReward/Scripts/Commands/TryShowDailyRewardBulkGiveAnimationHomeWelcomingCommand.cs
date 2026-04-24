using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.DailyReward.Scripts.Commands
{
	// Token: 0x02000A63 RID: 2659
	public class TryShowDailyRewardBulkGiveAnimationHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x17001108 RID: 4360
		// (get) Token: 0x06005A31 RID: 23089 RVA: 0x0001D851 File Offset: 0x0001BA51
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001109 RID: 4361
		// (get) Token: 0x06005A32 RID: 23090 RVA: 0x0001D854 File Offset: 0x0001BA54
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700110A RID: 4362
		// (get) Token: 0x06005A33 RID: 23091 RVA: 0x0001D857 File Offset: 0x0001BA57
		// (set) Token: 0x06005A34 RID: 23092 RVA: 0x0001D85F File Offset: 0x0001BA5F
		public bool IsShowed { get; private set; }

		// Token: 0x06005A35 RID: 23093 RVA: 0x0001D868 File Offset: 0x0001BA68
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06005A36 RID: 23094 RVA: 0x0001D86A File Offset: 0x0001BA6A
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06005A37 RID: 23095 RVA: 0x0001D86D File Offset: 0x0001BA6D
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06005A38 RID: 23096 RVA: 0x0001D870 File Offset: 0x0001BA70
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06005A39 RID: 23097 RVA: 0x0001D873 File Offset: 0x0001BA73
		public void Dispose()
		{
		}
	}
}
