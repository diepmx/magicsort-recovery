using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x02000633 RID: 1587
	public class StorePurchaseClickCommand : ICommand
	{
		// Token: 0x06002FB4 RID: 12212 RVA: 0x0000FC3C File Offset: 0x0000DE3C
		public void Initialize(IAPOrigin iapOrigin, string productId, IAPContext iapContext)
		{
		}

		// Token: 0x06002FB5 RID: 12213 RVA: 0x0000FC3E File Offset: 0x0000DE3E
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002FB6 RID: 12214 RVA: 0x0000FC41 File Offset: 0x0000DE41
		public void Dispose()
		{
		}

		// Token: 0x04001AEE RID: 6894
		private string _productId;

		// Token: 0x04001AEF RID: 6895
		private IAPOrigin _iapOrigin;

		// Token: 0x04001AF0 RID: 6896
		private IAPContext _iapContext;
	}
}
