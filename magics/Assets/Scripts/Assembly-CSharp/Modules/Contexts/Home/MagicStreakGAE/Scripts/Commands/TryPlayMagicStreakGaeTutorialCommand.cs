using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts.Commands
{
	// Token: 0x020008E4 RID: 2276
	public class TryPlayMagicStreakGaeTutorialCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x06004ADF RID: 19167 RVA: 0x0001881B File Offset: 0x00016A1B
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x06004AE0 RID: 19168 RVA: 0x0001881E File Offset: 0x00016A1E
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x06004AE1 RID: 19169 RVA: 0x00018821 File Offset: 0x00016A21
		public bool IsShowed { get; }

		// Token: 0x06004AE2 RID: 19170 RVA: 0x00018829 File Offset: 0x00016A29
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06004AE3 RID: 19171 RVA: 0x0001882B File Offset: 0x00016A2B
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06004AE4 RID: 19172 RVA: 0x0001882E File Offset: 0x00016A2E
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06004AE5 RID: 19173 RVA: 0x00018831 File Offset: 0x00016A31
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06004AE6 RID: 19174 RVA: 0x00018834 File Offset: 0x00016A34
		private Task<bool> TryForceOpenPopUp()
		{
			return null;
		}

		// Token: 0x06004AE7 RID: 19175 RVA: 0x00018837 File Offset: 0x00016A37
		public void Dispose()
		{
		}

		// Token: 0x04002B23 RID: 11043
		private MagicStreakGaeService _magicStreakGaeService;
	}
}
