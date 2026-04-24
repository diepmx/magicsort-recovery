using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Snitch.Scripts.UI
{
	// Token: 0x02000668 RID: 1640
	public class TryPlaySnitchActivationCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x0600311B RID: 12571 RVA: 0x00010282 File Offset: 0x0000E482
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x0600311C RID: 12572 RVA: 0x00010285 File Offset: 0x0000E485
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x0600311D RID: 12573 RVA: 0x00010288 File Offset: 0x0000E488
		// (set) Token: 0x0600311E RID: 12574 RVA: 0x00010290 File Offset: 0x0000E490
		public bool IsShowed { get; private set; }

		// Token: 0x0600311F RID: 12575 RVA: 0x00010299 File Offset: 0x0000E499
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06003120 RID: 12576 RVA: 0x0001029B File Offset: 0x0000E49B
		public void Dispose()
		{
		}

		// Token: 0x06003121 RID: 12577 RVA: 0x0001029D File Offset: 0x0000E49D
		private bool ShouldOpenActivationPopup()
		{
			return false;
		}

		// Token: 0x06003122 RID: 12578 RVA: 0x000102A0 File Offset: 0x0000E4A0
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003123 RID: 12579 RVA: 0x000102A3 File Offset: 0x0000E4A3
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06003124 RID: 12580 RVA: 0x000102A6 File Offset: 0x0000E4A6
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x04001BE2 RID: 7138
		private SnitchService _snitchService;

		// Token: 0x04001BE3 RID: 7139
		private LevelAndLevelConfigModel _lastWinLevelAndLevelConfig;
	}
}
