using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.JetpackRace.Scripts
{
	// Token: 0x020009B5 RID: 2485
	public class JetpackRaceRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x060053AD RID: 21421 RVA: 0x0001B5DD File Offset: 0x000197DD
		public JetpackRaceRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x060053AE RID: 21422 RVA: 0x0001B5E5 File Offset: 0x000197E5
		public void Initialize()
		{
		}

		// Token: 0x060053AF RID: 21423 RVA: 0x0001B5E7 File Offset: 0x000197E7
		public void Dispose()
		{
		}

		// Token: 0x060053B0 RID: 21424 RVA: 0x0001B5E9 File Offset: 0x000197E9
		public void CancelRequests()
		{
		}

		// Token: 0x060053B1 RID: 21425 RVA: 0x0001B5EB File Offset: 0x000197EB
		public Task<ApiResponse<JetPackRaceResponseModel>> Get(int eventType, string tournamentId, int score)
		{
			return null;
		}

		// Token: 0x060053B2 RID: 21426 RVA: 0x0001B5EE File Offset: 0x000197EE
		public Task<ApiResponse<JetPackRaceResponseModel>> Join(int eventType)
		{
			return null;
		}

		// Token: 0x060053B3 RID: 21427 RVA: 0x0001B5F1 File Offset: 0x000197F1
		public Task<ApiResponse<JetPackRaceResponseModel>> Claim(int eventType, string tournamentId, int score)
		{
			return null;
		}

		// Token: 0x060053B4 RID: 21428 RVA: 0x0001B5F4 File Offset: 0x000197F4
		public Task<ApiResponse<JetpackRaceGetNextRaceEndTimeResponseModel>> GetNextRaceEndTime(int eventType)
		{
			return null;
		}

		// Token: 0x0400300F RID: 12303
		private HttpProxy _httpProxy;

		// Token: 0x04003010 RID: 12304
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04003011 RID: 12305
		private CancellationTokenSource _cancellationTokenSource;
	}
}
