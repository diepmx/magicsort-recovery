using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.GamePlay.Loop.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x02000680 RID: 1664
	public class TryShowSkyJumpWithStageJoinPopUpOnLobbyReturnCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x0600323D RID: 12861 RVA: 0x000108CD File Offset: 0x0000EACD
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x0600323E RID: 12862 RVA: 0x000108D0 File Offset: 0x0000EAD0
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x0600323F RID: 12863 RVA: 0x000108D3 File Offset: 0x0000EAD3
		// (set) Token: 0x06003240 RID: 12864 RVA: 0x000108DB File Offset: 0x0000EADB
		public bool IsShowed { get; private set; }

		// Token: 0x06003241 RID: 12865 RVA: 0x000108E4 File Offset: 0x0000EAE4
		public TryShowSkyJumpWithStageJoinPopUpOnLobbyReturnCommand(ReturnToHomeSequenceService returnHomeService)
		{
		}

		// Token: 0x06003242 RID: 12866 RVA: 0x000108EC File Offset: 0x0000EAEC
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06003243 RID: 12867 RVA: 0x000108EE File Offset: 0x0000EAEE
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003244 RID: 12868 RVA: 0x000108F1 File Offset: 0x0000EAF1
		public void Dispose()
		{
		}

		// Token: 0x06003245 RID: 12869 RVA: 0x000108F3 File Offset: 0x0000EAF3
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06003246 RID: 12870 RVA: 0x000108F6 File Offset: 0x0000EAF6
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x04001C53 RID: 7251
		private readonly ReturnToHomeSequenceService _returnHomeService;
	}
}
