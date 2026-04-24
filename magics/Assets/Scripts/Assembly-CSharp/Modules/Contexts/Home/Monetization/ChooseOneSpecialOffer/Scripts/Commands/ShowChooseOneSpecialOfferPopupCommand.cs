using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts.UI;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts.Commands
{
	// Token: 0x02000836 RID: 2102
	public class ShowChooseOneSpecialOfferPopupCommand : ICommand
	{
		// Token: 0x06004386 RID: 17286 RVA: 0x0001641B File Offset: 0x0001461B
		public ShowChooseOneSpecialOfferPopupCommand(ChooseOneSpecialOfferPopupImpressionSource impressionSource)
		{
		}

		// Token: 0x06004387 RID: 17287 RVA: 0x00016423 File Offset: 0x00014623
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06004388 RID: 17288 RVA: 0x00016426 File Offset: 0x00014626
		public void Dispose()
		{
		}

		// Token: 0x04002670 RID: 9840
		private readonly ChooseOneSpecialOfferPopupImpressionSource _impressionSource;
	}
}
