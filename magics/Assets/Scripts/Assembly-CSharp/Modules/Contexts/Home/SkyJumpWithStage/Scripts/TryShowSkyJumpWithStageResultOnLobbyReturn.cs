using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x02000681 RID: 1665
	public class TryShowSkyJumpWithStageResultOnLobbyReturn : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06003247 RID: 12871 RVA: 0x000108F9 File Offset: 0x0000EAF9
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06003248 RID: 12872 RVA: 0x000108FC File Offset: 0x0000EAFC
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06003249 RID: 12873 RVA: 0x000108FF File Offset: 0x0000EAFF
		// (set) Token: 0x0600324A RID: 12874 RVA: 0x00010907 File Offset: 0x0000EB07
		public bool IsShowed { get; private set; }

		// Token: 0x0600324B RID: 12875 RVA: 0x00010910 File Offset: 0x0000EB10
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x0600324C RID: 12876 RVA: 0x00010912 File Offset: 0x0000EB12
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600324D RID: 12877 RVA: 0x00010915 File Offset: 0x0000EB15
		public void Dispose()
		{
		}

		// Token: 0x0600324E RID: 12878 RVA: 0x00010917 File Offset: 0x0000EB17
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x0600324F RID: 12879 RVA: 0x0001091A File Offset: 0x0000EB1A
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}
	}
}
