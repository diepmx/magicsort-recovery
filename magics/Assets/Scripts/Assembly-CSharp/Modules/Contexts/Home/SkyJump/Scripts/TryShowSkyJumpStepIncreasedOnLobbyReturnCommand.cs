using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006B9 RID: 1721
	public class TryShowSkyJumpStepIncreasedOnLobbyReturnCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x0600352B RID: 13611 RVA: 0x0001198A File Offset: 0x0000FB8A
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x0600352C RID: 13612 RVA: 0x0001198D File Offset: 0x0000FB8D
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x0600352D RID: 13613 RVA: 0x00011990 File Offset: 0x0000FB90
		// (set) Token: 0x0600352E RID: 13614 RVA: 0x00011998 File Offset: 0x0000FB98
		public bool IsShowed { get; private set; }

		// Token: 0x0600352F RID: 13615 RVA: 0x000119A1 File Offset: 0x0000FBA1
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06003530 RID: 13616 RVA: 0x000119A3 File Offset: 0x0000FBA3
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003531 RID: 13617 RVA: 0x000119A6 File Offset: 0x0000FBA6
		public void Dispose()
		{
		}

		// Token: 0x06003532 RID: 13618 RVA: 0x000119A8 File Offset: 0x0000FBA8
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06003533 RID: 13619 RVA: 0x000119AB File Offset: 0x0000FBAB
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}
	}
}
