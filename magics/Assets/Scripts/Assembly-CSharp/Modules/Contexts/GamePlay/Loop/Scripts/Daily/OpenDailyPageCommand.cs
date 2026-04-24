using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Daily
{
	// Token: 0x02000389 RID: 905
	public class OpenDailyPageCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x1700028C RID: 652
		// (get) Token: 0x0600136D RID: 4973 RVA: 0x00006E4A File Offset: 0x0000504A
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x0600136E RID: 4974 RVA: 0x00006E4D File Offset: 0x0000504D
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x0600136F RID: 4975 RVA: 0x00006E50 File Offset: 0x00005050
		// (set) Token: 0x06001370 RID: 4976 RVA: 0x00006E58 File Offset: 0x00005058
		public bool IsShowed { get; private set; }

		// Token: 0x06001371 RID: 4977 RVA: 0x00006E61 File Offset: 0x00005061
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x00006E63 File Offset: 0x00005063
		public void Dispose()
		{
		}

		// Token: 0x06001373 RID: 4979 RVA: 0x00006E65 File Offset: 0x00005065
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x00006E68 File Offset: 0x00005068
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x00006E6B File Offset: 0x0000506B
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x00006E6E File Offset: 0x0000506E
		private Task OpenDailyPage()
		{
			return null;
		}
	}
}
