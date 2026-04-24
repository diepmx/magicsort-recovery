using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.UI.TryAgainPopUpNs.Scripts
{
	// Token: 0x020002D0 RID: 720
	public class JetpackRaceWithStageTryAgainCommand : ITryAgainCommand, ICommand
	{
		// Token: 0x06000D07 RID: 3335 RVA: 0x0000514A File Offset: 0x0000334A
		public void Initialize()
		{
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x0000514C File Offset: 0x0000334C
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x0000514F File Offset: 0x0000334F
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x00005152 File Offset: 0x00003352
		public int GetPriority()
		{
			return 0;
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x00005155 File Offset: 0x00003355
		public void Dispose()
		{
		}

		// Token: 0x04000613 RID: 1555
		private bool _didPopupOpen;

		// Token: 0x04000614 RID: 1556
		private int _priority;
	}
}
