using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.DuckFestival.Scripts.Commands
{
	// Token: 0x02000A45 RID: 2629
	public class OpenDuckFestivalInfoPopUpCommand : ICommand
	{
		// Token: 0x0600593C RID: 22844 RVA: 0x0001D359 File Offset: 0x0001B559
		public OpenDuckFestivalInfoPopUpCommand(DuckFestivalPopUpImpressionSource source)
		{
		}

		// Token: 0x0600593D RID: 22845 RVA: 0x0001D361 File Offset: 0x0001B561
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600593E RID: 22846 RVA: 0x0001D364 File Offset: 0x0001B564
		public void Dispose()
		{
		}

		// Token: 0x04003340 RID: 13120
		private readonly DuckFestivalPopUpImpressionSource _source;
	}
}
