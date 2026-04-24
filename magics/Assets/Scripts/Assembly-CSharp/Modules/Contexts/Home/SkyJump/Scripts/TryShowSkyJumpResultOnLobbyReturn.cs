using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006B8 RID: 1720
	public class TryShowSkyJumpResultOnLobbyReturn : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06003521 RID: 13601 RVA: 0x0001195E File Offset: 0x0000FB5E
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06003522 RID: 13602 RVA: 0x00011961 File Offset: 0x0000FB61
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06003523 RID: 13603 RVA: 0x00011964 File Offset: 0x0000FB64
		// (set) Token: 0x06003524 RID: 13604 RVA: 0x0001196C File Offset: 0x0000FB6C
		public bool IsShowed { get; private set; }

		// Token: 0x06003525 RID: 13605 RVA: 0x00011975 File Offset: 0x0000FB75
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06003526 RID: 13606 RVA: 0x00011977 File Offset: 0x0000FB77
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003527 RID: 13607 RVA: 0x0001197A File Offset: 0x0000FB7A
		public void Dispose()
		{
		}

		// Token: 0x06003528 RID: 13608 RVA: 0x0001197C File Offset: 0x0000FB7C
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06003529 RID: 13609 RVA: 0x0001197F File Offset: 0x0000FB7F
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}
	}
}
