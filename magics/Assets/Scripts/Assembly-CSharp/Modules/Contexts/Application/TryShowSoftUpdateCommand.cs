using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Application
{
	// Token: 0x02000B3F RID: 2879
	public class TryShowSoftUpdateCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x170012C5 RID: 4805
		// (get) Token: 0x06006377 RID: 25463 RVA: 0x00020601 File Offset: 0x0001E801
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170012C6 RID: 4806
		// (get) Token: 0x06006378 RID: 25464 RVA: 0x00020604 File Offset: 0x0001E804
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170012C7 RID: 4807
		// (get) Token: 0x06006379 RID: 25465 RVA: 0x00020607 File Offset: 0x0001E807
		// (set) Token: 0x0600637A RID: 25466 RVA: 0x0002060F File Offset: 0x0001E80F
		public bool IsShowed { get; private set; }

		// Token: 0x0600637B RID: 25467 RVA: 0x00020618 File Offset: 0x0001E818
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x0600637C RID: 25468 RVA: 0x0002061A File Offset: 0x0001E81A
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600637D RID: 25469 RVA: 0x0002061D File Offset: 0x0001E81D
		public void Dispose()
		{
		}

		// Token: 0x0600637E RID: 25470 RVA: 0x0002061F File Offset: 0x0001E81F
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x0600637F RID: 25471 RVA: 0x00020622 File Offset: 0x0001E822
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x04003955 RID: 14677
		private UpdateService _updateService;

		// Token: 0x04003956 RID: 14678
		private IPopUpService _popUpService;
	}
}
