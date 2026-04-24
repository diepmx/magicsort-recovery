using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Snitch.Scripts.UI
{
	// Token: 0x0200066A RID: 1642
	public class TryShowSnitchPopUpOnLobbyReturnCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x0600312F RID: 12591 RVA: 0x000102DA File Offset: 0x0000E4DA
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06003130 RID: 12592 RVA: 0x000102DD File Offset: 0x0000E4DD
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06003131 RID: 12593 RVA: 0x000102E0 File Offset: 0x0000E4E0
		// (set) Token: 0x06003132 RID: 12594 RVA: 0x000102E8 File Offset: 0x0000E4E8
		public bool IsShowed { get; private set; }

		// Token: 0x06003133 RID: 12595 RVA: 0x000102F1 File Offset: 0x0000E4F1
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06003134 RID: 12596 RVA: 0x000102F3 File Offset: 0x0000E4F3
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003135 RID: 12597 RVA: 0x000102F6 File Offset: 0x0000E4F6
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06003136 RID: 12598 RVA: 0x000102F9 File Offset: 0x0000E4F9
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06003137 RID: 12599 RVA: 0x000102FC File Offset: 0x0000E4FC
		public void Dispose()
		{
		}

		// Token: 0x04001BE8 RID: 7144
		private SnitchService _service;

		// Token: 0x04001BE9 RID: 7145
		private IPopUpService _popUpService;
	}
}
