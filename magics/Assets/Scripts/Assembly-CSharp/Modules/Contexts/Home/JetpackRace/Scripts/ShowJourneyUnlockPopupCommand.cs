using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.Journey.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.JetpackRace.Scripts
{
	// Token: 0x020009BC RID: 2492
	public class ShowJourneyUnlockPopupCommand : ICommand
	{
		// Token: 0x06005416 RID: 21526 RVA: 0x0001B75A File Offset: 0x0001995A
		public ShowJourneyUnlockPopupCommand(PosterViewModel posterViewModel)
		{
		}

		// Token: 0x06005417 RID: 21527 RVA: 0x0001B762 File Offset: 0x00019962
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06005418 RID: 21528 RVA: 0x0001B765 File Offset: 0x00019965
		public void Dispose()
		{
		}

		// Token: 0x04003039 RID: 12345
		private readonly PosterViewModel _posterViewModel;
	}
}
