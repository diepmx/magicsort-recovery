using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.FirebaseNS.Scripts;
using Modules.Contexts.Application.GrandConfig.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.Application.TrackingSystems.Scripts;
using Modules.Infrastructure.Network.Http;

namespace Modules.Contexts.Application.RemoteConfig.Scripts
{
	// Token: 0x02000BE5 RID: 3045
	public class RemoteConfigHandler
	{
		// Token: 0x06006956 RID: 26966 RVA: 0x000222C1 File Offset: 0x000204C1
		public RemoteConfigHandler(FirebaseConfigPersistenceService firebaseConfigPersistenceService, GrandConfigPersistenceService grandConfigPersistenceService, BackendEnvironmentConfig backendEnvironmentConfig, HttpProxy httpProxy, FirebaseInitializer firebaseInitializer, AdjustInitializer adjustInitializer, IPlayerService playerService)
		{
		}

		// Token: 0x06006957 RID: 26967 RVA: 0x000222C9 File Offset: 0x000204C9
		public Task<RemoteConfigs> InitFirebaseAndEventSenderAndGetRemoteConfigs()
		{
			return null;
		}

		// Token: 0x04003D55 RID: 15701
		private FirebaseInitializer _firebaseInitializer;

		// Token: 0x04003D56 RID: 15702
		private FirebaseConfigPersistenceService _firebaseConfigPersistenceService;

		// Token: 0x04003D57 RID: 15703
		private GrandConfigPersistenceService _grandConfigPersistenceService;

		// Token: 0x04003D58 RID: 15704
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04003D59 RID: 15705
		private HttpProxy _httpProxy;

		// Token: 0x04003D5A RID: 15706
		private AdjustInitializer _adjustInitializer;

		// Token: 0x04003D5B RID: 15707
		private IPlayerService _playerService;
	}
}
