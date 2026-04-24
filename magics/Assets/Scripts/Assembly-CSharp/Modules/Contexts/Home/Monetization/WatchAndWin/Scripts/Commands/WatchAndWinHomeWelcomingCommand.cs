using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Monetization.WatchAndWin.Scripts.Commands
{
	// Token: 0x0200078A RID: 1930
	public class WatchAndWinHomeWelcomingCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06003CF2 RID: 15602 RVA: 0x000140C5 File Offset: 0x000122C5
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x06003CF3 RID: 15603 RVA: 0x000140C8 File Offset: 0x000122C8
		// (set) Token: 0x06003CF4 RID: 15604 RVA: 0x000140D0 File Offset: 0x000122D0
		public bool IsShowed { get; private set; }

		// Token: 0x06003CF5 RID: 15605 RVA: 0x000140D9 File Offset: 0x000122D9
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003CF6 RID: 15606 RVA: 0x000140DC File Offset: 0x000122DC
		public void Dispose()
		{
		}

		// Token: 0x06003CF7 RID: 15607 RVA: 0x000140DE File Offset: 0x000122DE
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06003CF8 RID: 15608 RVA: 0x000140E0 File Offset: 0x000122E0
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06003CF9 RID: 15609 RVA: 0x000140E3 File Offset: 0x000122E3
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}
	}
}
