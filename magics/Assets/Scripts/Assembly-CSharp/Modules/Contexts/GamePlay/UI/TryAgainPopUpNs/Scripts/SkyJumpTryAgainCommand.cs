using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.UI.TryAgainPopUpNs.Scripts
{
	// Token: 0x020002D2 RID: 722
	public class SkyJumpTryAgainCommand : ITryAgainCommand, ICommand
	{
		// Token: 0x06000D0F RID: 3343 RVA: 0x00005169 File Offset: 0x00003369
		public void Initialize()
		{
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0000516B File Offset: 0x0000336B
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x0000516E File Offset: 0x0000336E
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x00005171 File Offset: 0x00003371
		public int GetPriority()
		{
			return 0;
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x00005174 File Offset: 0x00003374
		public void Dispose()
		{
		}

		// Token: 0x04000619 RID: 1561
		private bool _didPopupOpen;

		// Token: 0x0400061A RID: 1562
		private int _priority;
	}
}
