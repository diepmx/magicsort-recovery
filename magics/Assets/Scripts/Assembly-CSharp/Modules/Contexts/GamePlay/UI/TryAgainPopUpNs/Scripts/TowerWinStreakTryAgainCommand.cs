using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.UI.TryAgainPopUpNs.Scripts
{
	// Token: 0x020002D4 RID: 724
	public class TowerWinStreakTryAgainCommand : ITryAgainCommand, ICommand
	{
		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000D1B RID: 3355 RVA: 0x00005193 File Offset: 0x00003393
		// (set) Token: 0x06000D1C RID: 3356 RVA: 0x0000519B File Offset: 0x0000339B
		public int LastScoreBeforeFail { get; set; }

		// Token: 0x06000D1D RID: 3357 RVA: 0x000051A4 File Offset: 0x000033A4
		public void Initialize()
		{
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x000051A6 File Offset: 0x000033A6
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x000051A9 File Offset: 0x000033A9
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x000051AC File Offset: 0x000033AC
		public int GetPriority()
		{
			return 0;
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x000051AF File Offset: 0x000033AF
		public void Dispose()
		{
		}

		// Token: 0x0400061D RID: 1565
		private bool _didPopupOpen;

		// Token: 0x0400061E RID: 1566
		private int _priority;
	}
}
