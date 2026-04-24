using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.BroomStreak.Scripts
{
	// Token: 0x02000AF9 RID: 2809
	public class BroomStreakHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x1700122D RID: 4653
		// (get) Token: 0x0600603F RID: 24639 RVA: 0x0001F6C6 File Offset: 0x0001D8C6
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700122E RID: 4654
		// (get) Token: 0x06006040 RID: 24640 RVA: 0x0001F6C9 File Offset: 0x0001D8C9
		// (set) Token: 0x06006041 RID: 24641 RVA: 0x0001F6D1 File Offset: 0x0001D8D1
		public bool IsShowed { get; set; }

		// Token: 0x06006042 RID: 24642 RVA: 0x0001F6DA File Offset: 0x0001D8DA
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06006043 RID: 24643 RVA: 0x0001F6DC File Offset: 0x0001D8DC
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06006044 RID: 24644 RVA: 0x0001F6DF File Offset: 0x0001D8DF
		public void Dispose()
		{
		}

		// Token: 0x06006045 RID: 24645 RVA: 0x0001F6E1 File Offset: 0x0001D8E1
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06006046 RID: 24646 RVA: 0x0001F6E4 File Offset: 0x0001D8E4
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x040037AC RID: 14252
		private BroomStreakService _service;

		// Token: 0x040037AD RID: 14253
		private BroomStreakStateService _BroomStreakStateService;
	}
}
