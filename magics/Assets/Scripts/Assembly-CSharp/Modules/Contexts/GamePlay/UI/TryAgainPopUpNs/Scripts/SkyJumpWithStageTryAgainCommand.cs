using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.UI.TryAgainPopUpNs.Scripts
{
	// Token: 0x020002D3 RID: 723
	public class SkyJumpWithStageTryAgainCommand : ITryAgainCommand, ICommand
	{
		// Token: 0x06000D15 RID: 3349 RVA: 0x0000517E File Offset: 0x0000337E
		public void Initialize()
		{
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x00005180 File Offset: 0x00003380
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x00005183 File Offset: 0x00003383
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x00005186 File Offset: 0x00003386
		public int GetPriority()
		{
			return 0;
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x00005189 File Offset: 0x00003389
		public void Dispose()
		{
		}

		// Token: 0x0400061B RID: 1563
		private bool _didPopupOpen;

		// Token: 0x0400061C RID: 1564
		private int _priority;
	}
}
