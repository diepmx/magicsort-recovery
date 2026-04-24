using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x02000682 RID: 1666
	public class TryShowSkyJumpWithStageStepIncreasedOnLobbyReturnCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06003251 RID: 12881 RVA: 0x00010925 File Offset: 0x0000EB25
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06003252 RID: 12882 RVA: 0x00010928 File Offset: 0x0000EB28
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06003253 RID: 12883 RVA: 0x0001092B File Offset: 0x0000EB2B
		// (set) Token: 0x06003254 RID: 12884 RVA: 0x00010933 File Offset: 0x0000EB33
		public bool IsShowed { get; private set; }

		// Token: 0x06003255 RID: 12885 RVA: 0x0001093C File Offset: 0x0000EB3C
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06003256 RID: 12886 RVA: 0x0001093E File Offset: 0x0000EB3E
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003257 RID: 12887 RVA: 0x00010941 File Offset: 0x0000EB41
		public void Dispose()
		{
		}

		// Token: 0x06003258 RID: 12888 RVA: 0x00010943 File Offset: 0x0000EB43
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06003259 RID: 12889 RVA: 0x00010946 File Offset: 0x0000EB46
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}
	}
}
