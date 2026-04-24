using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.Home.Common.Scripts;
using Modules.Contexts.Home.Journey.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.GamePlay.Loop.Scripts
{
	// Token: 0x02000358 RID: 856
	public class ReturnToHomeSequenceService : IService, IInitializable, IDisposable, IHomeIdleInterrupter
	{
		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06001242 RID: 4674 RVA: 0x00006A10 File Offset: 0x00004C10
		public bool IsPopupLimitAbEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x00006A13 File Offset: 0x00004C13
		public ReturnToHomeSequenceService(RemoteConfigs remoteConfigs, JourneyService journeyService)
		{
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x00006A1B File Offset: 0x00004C1B
		public void Initialize()
		{
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x00006A1D File Offset: 0x00004C1D
		public void LevelWin(LevelAndLevelConfigModel levelAndLevelConfigModel)
		{
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x00006A1F File Offset: 0x00004C1F
		public void LevelLoseOrQuit(LevelAndLevelConfigModel levelAndLevelConfigModel)
		{
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x00006A21 File Offset: 0x00004C21
		private void CancelSequence()
		{
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x00006A23 File Offset: 0x00004C23
		private List<IReturnToHomeSequenceCommand> SelectReturnToHomeSequence()
		{
			return null;
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x00006A26 File Offset: 0x00004C26
		public void Execute()
		{
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x00006A28 File Offset: 0x00004C28
		private Task ExecuteAsync(List<IReturnToHomeSequenceCommand> sequenceCommands)
		{
			return null;
		}

		// Token: 0x0600124B RID: 4683 RVA: 0x00006A2B File Offset: 0x00004C2B
		private bool AreRemainingCommandsSkippable(int startIndex, List<IReturnToHomeSequenceCommand> sequenceCommands)
		{
			return false;
		}

		// Token: 0x0600124C RID: 4684 RVA: 0x00006A2E File Offset: 0x00004C2E
		private void DisposeCommands()
		{
		}

		// Token: 0x0600124D RID: 4685 RVA: 0x00006A30 File Offset: 0x00004C30
		public void Dispose()
		{
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x00006A32 File Offset: 0x00004C32
		public bool IsInterrupting()
		{
			return false;
		}

		// Token: 0x040009FB RID: 2555
		private bool _isExecutionInProgress;

		// Token: 0x040009FC RID: 2556
		private bool _isLevelWin;

		// Token: 0x040009FD RID: 2557
		private CancellationTokenSource _cancellationTokenSource;

		// Token: 0x040009FE RID: 2558
		private LevelAndLevelConfigModel _lastLevelAndLevelConfigModel;

		// Token: 0x040009FF RID: 2559
		private List<IReturnToHomeSequenceCommand> _regularWinSequenceCommands;

		// Token: 0x04000A00 RID: 2560
		private List<IReturnToHomeSequenceCommand> _regularLoseSequenceCommands;

		// Token: 0x04000A01 RID: 2561
		private List<IReturnToHomeSequenceCommand> _dailyWinSequenceCommands;

		// Token: 0x04000A02 RID: 2562
		private List<IReturnToHomeSequenceCommand> _dailyLoseSequenceCommands;

		// Token: 0x04000A03 RID: 2563
		private readonly RemoteConfigs _remoteConfigs;

		// Token: 0x04000A04 RID: 2564
		private JourneyService _journeyService;
	}
}
