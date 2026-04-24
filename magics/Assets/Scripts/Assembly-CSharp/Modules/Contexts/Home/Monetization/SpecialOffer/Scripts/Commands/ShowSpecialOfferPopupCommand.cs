using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.Monetization.SpecialOffer.Scripts.UI;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts.Commands
{
	// Token: 0x020007DF RID: 2015
	public class ShowSpecialOfferPopupCommand : ICommand
	{
		// Token: 0x06004050 RID: 16464 RVA: 0x00015231 File Offset: 0x00013431
		public ShowSpecialOfferPopupCommand(SpecialOfferPopupImpressionSource impressionSource)
		{
		}

		// Token: 0x06004051 RID: 16465 RVA: 0x00015239 File Offset: 0x00013439
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06004052 RID: 16466 RVA: 0x0001523C File Offset: 0x0001343C
		public void Dispose()
		{
		}

		// Token: 0x040024AA RID: 9386
		private readonly SpecialOfferPopupImpressionSource _impressionSource;
	}
}
