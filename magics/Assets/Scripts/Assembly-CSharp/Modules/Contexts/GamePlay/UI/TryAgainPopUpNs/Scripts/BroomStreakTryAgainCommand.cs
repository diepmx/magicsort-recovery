using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.UI.TryAgainPopUpNs.Scripts
{
	// Token: 0x020002CD RID: 717
	public class BroomStreakTryAgainCommand : ITryAgainCommand, ICommand
	{
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x0000510F File Offset: 0x0000330F
		// (set) Token: 0x06000CF7 RID: 3319 RVA: 0x00005117 File Offset: 0x00003317
		public int LastScoreBeforeFail { get; set; }

		// Token: 0x06000CF8 RID: 3320 RVA: 0x00005120 File Offset: 0x00003320
		public void Initialize()
		{
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x00005122 File Offset: 0x00003322
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00005125 File Offset: 0x00003325
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00005128 File Offset: 0x00003328
		public int GetPriority()
		{
			return 0;
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x0000512B File Offset: 0x0000332B
		public void Dispose()
		{
		}

		// Token: 0x0400060E RID: 1550
		private bool _didPopupOpen;

		// Token: 0x0400060F RID: 1551
		private int _priority;
	}
}
