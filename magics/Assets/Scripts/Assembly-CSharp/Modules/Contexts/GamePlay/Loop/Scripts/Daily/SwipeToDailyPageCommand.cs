using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Daily
{
	// Token: 0x0200038A RID: 906
	public class SwipeToDailyPageCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06001378 RID: 4984 RVA: 0x00006E79 File Offset: 0x00005079
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06001379 RID: 4985 RVA: 0x00006E7C File Offset: 0x0000507C
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x0600137A RID: 4986 RVA: 0x00006E7F File Offset: 0x0000507F
		// (set) Token: 0x0600137B RID: 4987 RVA: 0x00006E87 File Offset: 0x00005087
		public bool IsShowed { get; private set; }

		// Token: 0x0600137C RID: 4988 RVA: 0x00006E90 File Offset: 0x00005090
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x00006E92 File Offset: 0x00005092
		public void Dispose()
		{
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x00006E94 File Offset: 0x00005094
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x0600137F RID: 4991 RVA: 0x00006E97 File Offset: 0x00005097
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x00006E9A File Offset: 0x0000509A
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x00006E9D File Offset: 0x0000509D
		private Task SwipeToDailyPage()
		{
			return null;
		}

		// Token: 0x04000A5B RID: 2651
		private LevelAndLevelConfigModel _lastWinLevelAndLevelConfigModel;
	}
}
