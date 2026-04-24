using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Collection.Scripts
{
	// Token: 0x02000A83 RID: 2691
	public class CollectionStateService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06005B84 RID: 23428 RVA: 0x0001DE85 File Offset: 0x0001C085
		public CollectionStateService(IPlayerService playerService, RemoteConfigs remoteConfigs, CollectionService service, CollectionDataService dataService)
		{
		}

		// Token: 0x06005B85 RID: 23429 RVA: 0x0001DE8D File Offset: 0x0001C08D
		public void Initialize()
		{
		}

		// Token: 0x06005B86 RID: 23430 RVA: 0x0001DE8F File Offset: 0x0001C08F
		public void Dispose()
		{
		}

		// Token: 0x06005B87 RID: 23431 RVA: 0x0002A60C File Offset: 0x0002880C
		private CollectionStateType GetEventState()
		{
			return CollectionStateType.NoCachedEvent;
		}

		// Token: 0x06005B88 RID: 23432 RVA: 0x0001DE91 File Offset: 0x0001C091
		private CollectionConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x06005B89 RID: 23433 RVA: 0x0001DE94 File Offset: 0x0001C094
		public bool ShouldFetchCurrentEvent()
		{
			return false;
		}

		// Token: 0x06005B8A RID: 23434 RVA: 0x0001DE97 File Offset: 0x0001C097
		public bool IsInProgress()
		{
			return false;
		}

		// Token: 0x06005B8B RID: 23435 RVA: 0x0001DE9A File Offset: 0x0001C09A
		public bool IsNotIntroduced()
		{
			return false;
		}

		// Token: 0x06005B8C RID: 23436 RVA: 0x0001DE9D File Offset: 0x0001C09D
		public bool IsTimeUp()
		{
			return false;
		}

		// Token: 0x06005B8D RID: 23437 RVA: 0x0001DEA0 File Offset: 0x0001C0A0
		public bool IsEligible()
		{
			return false;
		}

		// Token: 0x06005B8E RID: 23438 RVA: 0x0001DEA3 File Offset: 0x0001C0A3
		public bool IsEventEnabled()
		{
			return false;
		}

		// Token: 0x04003455 RID: 13397
		private CollectionStateType _lastState;

		// Token: 0x04003456 RID: 13398
		private IPlayerService _playerService;

		// Token: 0x04003457 RID: 13399
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04003458 RID: 13400
		private CollectionService _service;

		// Token: 0x04003459 RID: 13401
		private CollectionDataService _dataService;
	}
}
