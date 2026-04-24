using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Daily
{
	// Token: 0x02000387 RID: 903
	public class GiveDailyProgressBarStepRewards : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000289 RID: 649
		// (get) Token: 0x0600135F RID: 4959 RVA: 0x00006E0E File Offset: 0x0000500E
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06001360 RID: 4960 RVA: 0x00006E11 File Offset: 0x00005011
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06001361 RID: 4961 RVA: 0x00006E14 File Offset: 0x00005014
		// (set) Token: 0x06001362 RID: 4962 RVA: 0x00006E1C File Offset: 0x0000501C
		public bool IsShowed { get; private set; }

		// Token: 0x06001363 RID: 4963 RVA: 0x00006E25 File Offset: 0x00005025
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06001364 RID: 4964 RVA: 0x00006E27 File Offset: 0x00005027
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x00006E2A File Offset: 0x0000502A
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x00006E2D File Offset: 0x0000502D
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x00006E30 File Offset: 0x00005030
		private Task GiveDailyLevelProgressbarStepRewards()
		{
			return null;
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x00006E33 File Offset: 0x00005033
		public void Dispose()
		{
		}

		// Token: 0x04000A56 RID: 2646
		private CancellationToken _cancellationToken;

		// Token: 0x04000A57 RID: 2647
		private LevelAndLevelConfigModel _lastWinLevelAndLevelConfigModel;
	}
}
