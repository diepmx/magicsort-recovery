using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Home.Common.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts
{
	// Token: 0x0200034F RID: 847
	public class HomeWelcomingSequenceCommand : ICommand, IHomeIdleInterrupter
	{
		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060011E7 RID: 4583 RVA: 0x000068E0 File Offset: 0x00004AE0
		private bool IsPopupLimitAbEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060011E9 RID: 4585 RVA: 0x000068EB File Offset: 0x00004AEB
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x000068EE File Offset: 0x00004AEE
		private bool AreRemainingCommandsSkippable(int startIndex)
		{
			return false;
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x000068F1 File Offset: 0x00004AF1
		private void CancelSequence()
		{
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x000068F3 File Offset: 0x00004AF3
		private void DisposeCommands()
		{
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x000068F5 File Offset: 0x00004AF5
		public void Dispose()
		{
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x000068F7 File Offset: 0x00004AF7
		public bool IsInterrupting()
		{
			return false;
		}

		// Token: 0x040009ED RID: 2541
		private bool _isExecutionInProgress;

		// Token: 0x040009EE RID: 2542
		private readonly RemoteConfigs _remoteConfigs;

		// Token: 0x040009EF RID: 2543
		private readonly List<IHomeWelcomingSequenceCommand> _sequenceCommands;

		// Token: 0x040009F0 RID: 2544
		private CancellationTokenSource _cancellationTokenSource;
	}
}
