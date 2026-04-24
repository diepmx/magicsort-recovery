using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;

namespace Modules.Contexts.Application.Vibration.Scripts
{
	// Token: 0x02000B4F RID: 2895
	public class VibrationRemoteService : IInitializable
	{
		// Token: 0x060063AD RID: 25517 RVA: 0x00020716 File Offset: 0x0001E916
		public VibrationRemoteService(BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x060063AE RID: 25518 RVA: 0x0002071E File Offset: 0x0001E91E
		public void Initialize()
		{
		}

		// Token: 0x060063AF RID: 25519 RVA: 0x00020720 File Offset: 0x0001E920
		public Task<ApiResponse<PutFileResponse>> PutFile(string fileName, string serializedData)
		{
			return null;
		}

		// Token: 0x060063B0 RID: 25520 RVA: 0x00020723 File Offset: 0x0001E923
		public Task<ApiResponse<string>> GetFile(string link)
		{
			return null;
		}

		// Token: 0x04003993 RID: 14739
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04003994 RID: 14740
		private HttpProxy _httpProxy;
	}
}
