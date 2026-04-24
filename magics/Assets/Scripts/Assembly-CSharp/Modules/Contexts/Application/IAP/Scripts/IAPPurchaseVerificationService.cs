using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;
using UnityEngine.Purchasing;

namespace Modules.Contexts.Application.IAP.Scripts
{
	// Token: 0x02000BCA RID: 3018
	public class IAPPurchaseVerificationService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06006861 RID: 26721 RVA: 0x00021C9B File Offset: 0x0001FE9B
		public IAPPurchaseVerificationService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06006862 RID: 26722 RVA: 0x00021CA3 File Offset: 0x0001FEA3
		public void Initialize()
		{
		}

		// Token: 0x06006863 RID: 26723 RVA: 0x00021CA5 File Offset: 0x0001FEA5
		public void Dispose()
		{
		}

		// Token: 0x06006864 RID: 26724 RVA: 0x00021CA7 File Offset: 0x0001FEA7
		public Task<ApiResponse<IAPPurchaseVerificationResponse>> GetVerificationResult(string productId, PurchaseEventArgs argsPurchasedProduct)
		{
			return null;
		}

		// Token: 0x04003CBC RID: 15548
		private HttpProxy _httpProxy;

		// Token: 0x04003CBD RID: 15549
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04003CBE RID: 15550
		private CancellationTokenSource _cancellationTokenSource;
	}
}
