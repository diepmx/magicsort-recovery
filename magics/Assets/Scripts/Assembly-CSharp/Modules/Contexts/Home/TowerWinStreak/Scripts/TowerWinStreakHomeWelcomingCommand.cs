using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts
{
	// Token: 0x020004F5 RID: 1269
	public class TowerWinStreakHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x0600254F RID: 9551 RVA: 0x0000CAA9 File Offset: 0x0000ACA9
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06002550 RID: 9552 RVA: 0x0000CAAC File Offset: 0x0000ACAC
		// (set) Token: 0x06002551 RID: 9553 RVA: 0x0000CAB4 File Offset: 0x0000ACB4
		public bool IsShowed { get; set; }

		// Token: 0x06002552 RID: 9554 RVA: 0x0000CABD File Offset: 0x0000ACBD
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06002553 RID: 9555 RVA: 0x0000CABF File Offset: 0x0000ACBF
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002554 RID: 9556 RVA: 0x0000CAC2 File Offset: 0x0000ACC2
		public void Dispose()
		{
		}

		// Token: 0x06002555 RID: 9557 RVA: 0x0000CAC4 File Offset: 0x0000ACC4
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06002556 RID: 9558 RVA: 0x0000CAC7 File Offset: 0x0000ACC7
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x040013F4 RID: 5108
		private TowerWinStreakStateService _towerWinStreakStateService;
	}
}
