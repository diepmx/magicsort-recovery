using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x02000914 RID: 2324
	public class TryShowMagicPassFinishedCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x06004D4F RID: 19791 RVA: 0x000193FA File Offset: 0x000175FA
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x06004D50 RID: 19792 RVA: 0x000193FD File Offset: 0x000175FD
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x06004D51 RID: 19793 RVA: 0x00019400 File Offset: 0x00017600
		// (set) Token: 0x06004D52 RID: 19794 RVA: 0x00019408 File Offset: 0x00017608
		public bool IsShowed { get; private set; }

		// Token: 0x06004D53 RID: 19795 RVA: 0x00019411 File Offset: 0x00017611
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06004D54 RID: 19796 RVA: 0x00019413 File Offset: 0x00017613
		public void Dispose()
		{
		}

		// Token: 0x06004D55 RID: 19797 RVA: 0x00019415 File Offset: 0x00017615
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06004D56 RID: 19798 RVA: 0x00019418 File Offset: 0x00017618
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06004D57 RID: 19799 RVA: 0x0001941B File Offset: 0x0001761B
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x04002C91 RID: 11409
		private MagicPassService _service;
	}
}
