using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Network.Http;

namespace Modules.Contexts.Application.ServerCommunication.Scripts.Login
{
	// Token: 0x02000B82 RID: 2946
	public class LoginRemoteService
	{
		// Token: 0x06006491 RID: 25745 RVA: 0x00020AF5 File Offset: 0x0001ECF5
		public LoginRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06006492 RID: 25746 RVA: 0x00020AFD File Offset: 0x0001ECFD
		public Task<ApiResponse<LoginResponse>> LoginAsync(string userId, string facebookId)
		{
			return null;
		}

		// Token: 0x04003AA1 RID: 15009
		private HttpProxy _httpProxy;

		// Token: 0x04003AA2 RID: 15010
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04003AA3 RID: 15011
		private const float _timeout = 3f;
	}
}
