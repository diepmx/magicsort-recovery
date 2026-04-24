using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts
{
	// Token: 0x02000356 RID: 854
	public class OpenHomePageCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x1700024D RID: 589
		// (get) Token: 0x0600122C RID: 4652 RVA: 0x000069B2 File Offset: 0x00004BB2
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x0600122D RID: 4653 RVA: 0x000069B5 File Offset: 0x00004BB5
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x0600122E RID: 4654 RVA: 0x000069B8 File Offset: 0x00004BB8
		// (set) Token: 0x0600122F RID: 4655 RVA: 0x000069C0 File Offset: 0x00004BC0
		public bool IsShowed { get; private set; }

		// Token: 0x06001230 RID: 4656 RVA: 0x000069C9 File Offset: 0x00004BC9
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x000069CB File Offset: 0x00004BCB
		public void Dispose()
		{
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x000069CD File Offset: 0x00004BCD
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x000069D0 File Offset: 0x00004BD0
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x000069D3 File Offset: 0x00004BD3
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x000069D6 File Offset: 0x00004BD6
		private Task OpenHomePage()
		{
			return null;
		}
	}
}
