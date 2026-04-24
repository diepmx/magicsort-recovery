using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006B7 RID: 1719
	public class TryShowSkyJumpJoinPopUpOnLobbyReturnCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x06003517 RID: 13591 RVA: 0x00011932 File Offset: 0x0000FB32
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x06003518 RID: 13592 RVA: 0x00011935 File Offset: 0x0000FB35
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06003519 RID: 13593 RVA: 0x00011938 File Offset: 0x0000FB38
		// (set) Token: 0x0600351A RID: 13594 RVA: 0x00011940 File Offset: 0x0000FB40
		public bool IsShowed { get; private set; }

		// Token: 0x0600351B RID: 13595 RVA: 0x00011949 File Offset: 0x0000FB49
		public TryShowSkyJumpJoinPopUpOnLobbyReturnCommand(ReturnToHomeSequenceService returnHomeService)
		{
		}

		// Token: 0x0600351C RID: 13596 RVA: 0x00011951 File Offset: 0x0000FB51
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x0600351D RID: 13597 RVA: 0x00011953 File Offset: 0x0000FB53
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600351E RID: 13598 RVA: 0x00011956 File Offset: 0x0000FB56
		public void Dispose()
		{
		}

		// Token: 0x0600351F RID: 13599 RVA: 0x00011958 File Offset: 0x0000FB58
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06003520 RID: 13600 RVA: 0x0001195B File Offset: 0x0000FB5B
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x04001DDD RID: 7645
		private readonly ReturnToHomeSequenceService _returnHomeService;
	}
}
