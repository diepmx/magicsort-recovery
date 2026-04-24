using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService
{
	// Token: 0x020003A7 RID: 935
	public class LevelModelRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06001481 RID: 5249 RVA: 0x0000738C File Offset: 0x0000558C
		public LevelModelRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x00007394 File Offset: 0x00005594
		public void Initialize()
		{
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x00007396 File Offset: 0x00005596
		public Task<List<string>> GetGivenSeedsAsString(List<string> fileNames)
		{
			return null;
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x00007399 File Offset: 0x00005599
		private List<string> ParseSeedsJson(string json)
		{
			return null;
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x0000739C File Offset: 0x0000559C
		private List<string> ParseSeedsJsonOptimized(string json)
		{
			return null;
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x0000739F File Offset: 0x0000559F
		public void Dispose()
		{
		}

		// Token: 0x04000B00 RID: 2816
		private HttpProxy _httpProxy;

		// Token: 0x04000B01 RID: 2817
		private BackendEnvironmentConfig _backendEnvironmentConfig;
	}
}
