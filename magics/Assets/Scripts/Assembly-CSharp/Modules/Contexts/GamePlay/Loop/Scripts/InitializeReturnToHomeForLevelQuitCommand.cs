using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts
{
	// Token: 0x02000354 RID: 852
	public class InitializeReturnToHomeForLevelQuitCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06001216 RID: 4630 RVA: 0x00006956 File Offset: 0x00004B56
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06001217 RID: 4631 RVA: 0x00006959 File Offset: 0x00004B59
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06001218 RID: 4632 RVA: 0x0000695C File Offset: 0x00004B5C
		// (set) Token: 0x06001219 RID: 4633 RVA: 0x00006964 File Offset: 0x00004B64
		public bool IsShowed { get; private set; }

		// Token: 0x0600121A RID: 4634 RVA: 0x0000696D File Offset: 0x00004B6D
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x0000696F File Offset: 0x00004B6F
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x00006972 File Offset: 0x00004B72
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x00006975 File Offset: 0x00004B75
		private void PrepareHomeUi()
		{
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x00006977 File Offset: 0x00004B77
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x0000697A File Offset: 0x00004B7A
		public void Dispose()
		{
		}
	}
}
