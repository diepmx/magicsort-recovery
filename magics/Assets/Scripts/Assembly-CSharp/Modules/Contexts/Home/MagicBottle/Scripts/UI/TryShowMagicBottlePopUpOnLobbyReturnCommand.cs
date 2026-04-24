using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.MagicBottle.Scripts.UI
{
	// Token: 0x02000950 RID: 2384
	public class TryShowMagicBottlePopUpOnLobbyReturnCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x06004FAC RID: 20396 RVA: 0x00019FD2 File Offset: 0x000181D2
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x06004FAD RID: 20397 RVA: 0x00019FD5 File Offset: 0x000181D5
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06004FAE RID: 20398 RVA: 0x00019FD8 File Offset: 0x000181D8
		// (set) Token: 0x06004FAF RID: 20399 RVA: 0x00019FE0 File Offset: 0x000181E0
		public bool IsShowed { get; private set; }

		// Token: 0x06004FB0 RID: 20400 RVA: 0x00019FE9 File Offset: 0x000181E9
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06004FB1 RID: 20401 RVA: 0x00019FEB File Offset: 0x000181EB
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06004FB2 RID: 20402 RVA: 0x00019FEE File Offset: 0x000181EE
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06004FB3 RID: 20403 RVA: 0x00019FF1 File Offset: 0x000181F1
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06004FB4 RID: 20404 RVA: 0x00019FF4 File Offset: 0x000181F4
		public void Dispose()
		{
		}

		// Token: 0x04002DCD RID: 11725
		private MagicBottleService _magicBottleService;

		// Token: 0x04002DCE RID: 11726
		private IPopUpService _popUpService;
	}
}
