using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts
{
	// Token: 0x0200035D RID: 861
	public class TryShowRateUsCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06001286 RID: 4742 RVA: 0x00006B19 File Offset: 0x00004D19
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06001287 RID: 4743 RVA: 0x00006B1C File Offset: 0x00004D1C
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06001288 RID: 4744 RVA: 0x00006B1F File Offset: 0x00004D1F
		// (set) Token: 0x06001289 RID: 4745 RVA: 0x00006B27 File Offset: 0x00004D27
		public bool IsShowed { get; private set; }

		// Token: 0x0600128A RID: 4746 RVA: 0x00006B30 File Offset: 0x00004D30
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x00006B32 File Offset: 0x00004D32
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x00006B35 File Offset: 0x00004D35
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x00006B38 File Offset: 0x00004D38
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x00006B3B File Offset: 0x00004D3B
		private Task TryShowRateUsPopup()
		{
			return null;
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x00006B3E File Offset: 0x00004D3E
		public void Dispose()
		{
		}
	}
}
