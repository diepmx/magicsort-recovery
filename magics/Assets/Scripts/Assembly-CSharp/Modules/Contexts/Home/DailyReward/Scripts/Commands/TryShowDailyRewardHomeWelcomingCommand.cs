using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.DailyReward.Scripts.Commands
{
	// Token: 0x02000A65 RID: 2661
	public class TryShowDailyRewardHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x1700110E RID: 4366
		// (get) Token: 0x06005A45 RID: 23109 RVA: 0x0001D8A9 File Offset: 0x0001BAA9
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700110F RID: 4367
		// (get) Token: 0x06005A46 RID: 23110 RVA: 0x0001D8AC File Offset: 0x0001BAAC
		// (set) Token: 0x06005A47 RID: 23111 RVA: 0x0001D8B4 File Offset: 0x0001BAB4
		public bool IsShowed { get; private set; }

		// Token: 0x06005A48 RID: 23112 RVA: 0x0001D8BD File Offset: 0x0001BABD
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06005A49 RID: 23113 RVA: 0x0001D8BF File Offset: 0x0001BABF
		public void Dispose()
		{
		}

		// Token: 0x06005A4A RID: 23114 RVA: 0x0001D8C1 File Offset: 0x0001BAC1
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06005A4B RID: 23115 RVA: 0x0001D8C4 File Offset: 0x0001BAC4
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06005A4C RID: 23116 RVA: 0x0001D8C7 File Offset: 0x0001BAC7
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x040033B7 RID: 13239
		private DailyRewardService _dailyRewardService;
	}
}
