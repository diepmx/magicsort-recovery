using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.Monetization.WatchAndWin.Scripts.UI;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Monetization.WatchAndWin.Scripts.Commands
{
	// Token: 0x02000788 RID: 1928
	public class OpenWatchAndWinPopupCommand : ICommand
	{
		// Token: 0x06003CE5 RID: 15589 RVA: 0x0001408C File Offset: 0x0001228C
		public OpenWatchAndWinPopupCommand(WatchAndWinPopupImpressionSource impressionSource)
		{
		}

		// Token: 0x06003CE6 RID: 15590 RVA: 0x00014094 File Offset: 0x00012294
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003CE7 RID: 15591 RVA: 0x00014097 File Offset: 0x00012297
		public void Dispose()
		{
		}

		// Token: 0x040022EA RID: 8938
		private readonly WatchAndWinPopupImpressionSource _impressionSource;
	}
}
