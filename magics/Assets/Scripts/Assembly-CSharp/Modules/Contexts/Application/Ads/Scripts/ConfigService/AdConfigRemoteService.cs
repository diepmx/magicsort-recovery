using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.Network.Http;

namespace Modules.Contexts.Application.Ads.Scripts.ConfigService
{
	// Token: 0x02000C2A RID: 3114
	public class AdConfigRemoteService
	{
		// Token: 0x06006DBC RID: 28092 RVA: 0x00023461 File Offset: 0x00021661
		public AdConfigRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06006DBD RID: 28093 RVA: 0x00023469 File Offset: 0x00021669
		public void Initialize()
		{
		}

		// Token: 0x06006DBE RID: 28094 RVA: 0x0002346B File Offset: 0x0002166B
		public void CancelRequests()
		{
		}

		// Token: 0x06006DBF RID: 28095 RVA: 0x0002346D File Offset: 0x0002166D
		public void Dispose()
		{
		}

		// Token: 0x06006DC0 RID: 28096 RVA: 0x0002346F File Offset: 0x0002166F
		public Task<ApiResponse<AdConfigResponseModel>> GetAdConfigModel(double firstCpmAsDollar, AdjustAttributionModel adjustAttributionModel, int configType, bool isNewUser)
		{
			return null;
		}

		// Token: 0x04003EC6 RID: 16070
		private HttpProxy _httpProxy;

		// Token: 0x04003EC7 RID: 16071
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04003EC8 RID: 16072
		private CancellationTokenSource _cancellationTokenSource;
	}
}
