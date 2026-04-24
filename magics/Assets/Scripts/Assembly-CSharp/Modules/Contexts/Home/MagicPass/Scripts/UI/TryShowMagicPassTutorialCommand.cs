using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x02000916 RID: 2326
	public class TryShowMagicPassTutorialCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x06004D62 RID: 19810 RVA: 0x0001944F File Offset: 0x0001764F
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x06004D63 RID: 19811 RVA: 0x00019452 File Offset: 0x00017652
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x06004D64 RID: 19812 RVA: 0x00019455 File Offset: 0x00017655
		// (set) Token: 0x06004D65 RID: 19813 RVA: 0x0001945D File Offset: 0x0001765D
		public bool IsShowed { get; private set; }

		// Token: 0x06004D66 RID: 19814 RVA: 0x00019466 File Offset: 0x00017666
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06004D67 RID: 19815 RVA: 0x00019468 File Offset: 0x00017668
		public void Dispose()
		{
		}

		// Token: 0x06004D68 RID: 19816 RVA: 0x0001946A File Offset: 0x0001766A
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06004D69 RID: 19817 RVA: 0x0001946D File Offset: 0x0001766D
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06004D6A RID: 19818 RVA: 0x00019470 File Offset: 0x00017670
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x04002C95 RID: 11413
		private MagicPassService _service;
	}
}
