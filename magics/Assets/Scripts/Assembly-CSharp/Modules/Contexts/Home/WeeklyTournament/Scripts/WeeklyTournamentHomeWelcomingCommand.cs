using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts
{
	// Token: 0x020004D0 RID: 1232
	public class WeeklyTournamentHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x0600239B RID: 9115 RVA: 0x0000C0C8 File Offset: 0x0000A2C8
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x0600239C RID: 9116 RVA: 0x0000C0CB File Offset: 0x0000A2CB
		// (set) Token: 0x0600239D RID: 9117 RVA: 0x0000C0D3 File Offset: 0x0000A2D3
		public bool IsShowed { get; private set; }

		// Token: 0x0600239E RID: 9118 RVA: 0x0000C0DC File Offset: 0x0000A2DC
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x0600239F RID: 9119 RVA: 0x0000C0DE File Offset: 0x0000A2DE
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x060023A0 RID: 9120 RVA: 0x0000C0E1 File Offset: 0x0000A2E1
		public void Dispose()
		{
		}

		// Token: 0x060023A1 RID: 9121 RVA: 0x0000C0E3 File Offset: 0x0000A2E3
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x060023A2 RID: 9122 RVA: 0x0000C0E6 File Offset: 0x0000A2E6
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}
	}
}
