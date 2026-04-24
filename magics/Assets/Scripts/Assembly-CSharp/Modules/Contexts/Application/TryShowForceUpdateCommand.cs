using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Application
{
	// Token: 0x02000B3E RID: 2878
	public class TryShowForceUpdateCommand : IHomeWelcomingSequenceCommand, ICommand
	{
		// Token: 0x170012C3 RID: 4803
		// (get) Token: 0x0600636E RID: 25454 RVA: 0x000205D8 File Offset: 0x0001E7D8
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170012C4 RID: 4804
		// (get) Token: 0x0600636F RID: 25455 RVA: 0x000205DB File Offset: 0x0001E7DB
		// (set) Token: 0x06006370 RID: 25456 RVA: 0x000205E3 File Offset: 0x0001E7E3
		public bool IsShowed { get; private set; }

		// Token: 0x06006371 RID: 25457 RVA: 0x000205EC File Offset: 0x0001E7EC
		public void Initialize(CancellationToken cancellationToken)
		{
		}

		// Token: 0x06006372 RID: 25458 RVA: 0x000205EE File Offset: 0x0001E7EE
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06006373 RID: 25459 RVA: 0x000205F1 File Offset: 0x0001E7F1
		public void Dispose()
		{
		}

		// Token: 0x06006374 RID: 25460 RVA: 0x000205F3 File Offset: 0x0001E7F3
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06006375 RID: 25461 RVA: 0x000205F6 File Offset: 0x0001E7F6
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x04003952 RID: 14674
		private UpdateService _updateService;

		// Token: 0x04003953 RID: 14675
		private IPopUpService _popUpService;
	}
}
