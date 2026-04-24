using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.UI.TryAgainPopUpNs.Scripts
{
	// Token: 0x020002CF RID: 719
	public class JetpackRaceTryAgainCommand : ITryAgainCommand, ICommand
	{
		// Token: 0x06000D01 RID: 3329 RVA: 0x00005135 File Offset: 0x00003335
		public void Initialize()
		{
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x00005137 File Offset: 0x00003337
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x0000513A File Offset: 0x0000333A
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x0000513D File Offset: 0x0000333D
		public int GetPriority()
		{
			return 0;
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x00005140 File Offset: 0x00003340
		public void Dispose()
		{
		}

		// Token: 0x04000611 RID: 1553
		private bool _didPopupOpen;

		// Token: 0x04000612 RID: 1554
		private int _priority;
	}
}
