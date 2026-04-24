using System;
using JetBrains.Annotations;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006A8 RID: 1704
	public class SkyJumpDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, IDeletable, ISyncable
	{
		// Token: 0x0600345C RID: 13404 RVA: 0x000115AD File Offset: 0x0000F7AD
		public SkyJumpDataService(ISaveLoad<SkyJumpModel> saveLoad)
		{
		}

		// Token: 0x0600345D RID: 13405 RVA: 0x000115B5 File Offset: 0x0000F7B5
		public void Initialize()
		{
		}

		// Token: 0x0600345E RID: 13406 RVA: 0x000115B7 File Offset: 0x0000F7B7
		public void Dispose()
		{
		}

		// Token: 0x0600345F RID: 13407 RVA: 0x000115B9 File Offset: 0x0000F7B9
		public void LateUpdate()
		{
		}

		// Token: 0x06003460 RID: 13408 RVA: 0x000115BB File Offset: 0x0000F7BB
		public void DeleteData()
		{
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x000115BD File Offset: 0x0000F7BD
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x06003462 RID: 13410 RVA: 0x000115BF File Offset: 0x0000F7BF
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06003463 RID: 13411 RVA: 0x000115C2 File Offset: 0x0000F7C2
		public void DataSynced()
		{
		}

		// Token: 0x06003464 RID: 13412 RVA: 0x000115C4 File Offset: 0x0000F7C4
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06003465 RID: 13413 RVA: 0x000115C7 File Offset: 0x0000F7C7
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06003466 RID: 13414 RVA: 0x000115CA File Offset: 0x0000F7CA
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06003467 RID: 13415 RVA: 0x000115CC File Offset: 0x0000F7CC
		public void Fall()
		{
		}

		// Token: 0x06003468 RID: 13416 RVA: 0x000115CE File Offset: 0x0000F7CE
		public void IncreaseScore()
		{
		}

		// Token: 0x06003469 RID: 13417 RVA: 0x000115D0 File Offset: 0x0000F7D0
		public int GetScore()
		{
			return 0;
		}

		// Token: 0x0600346A RID: 13418 RVA: 0x000115D3 File Offset: 0x0000F7D3
		public int GetLastSeenScore()
		{
			return 0;
		}

		// Token: 0x0600346B RID: 13419 RVA: 0x000115D6 File Offset: 0x0000F7D6
		public bool IsEventIntroducedEverInLifeTime()
		{
			return false;
		}

		// Token: 0x0600346C RID: 13420 RVA: 0x000115D9 File Offset: 0x0000F7D9
		public void MarkEventIntroduced()
		{
		}

		// Token: 0x0600346D RID: 13421 RVA: 0x000115DB File Offset: 0x0000F7DB
		public void SetClaimedLocally()
		{
		}

		// Token: 0x0600346E RID: 13422 RVA: 0x000115DD File Offset: 0x0000F7DD
		[CanBeNull]
		public SkyJumpCacheModel GetCachedRace()
		{
			return null;
		}

		// Token: 0x0600346F RID: 13423 RVA: 0x000115E0 File Offset: 0x0000F7E0
		public void CacheRace(SkyJumpCacheModel cacheModel)
		{
		}

		// Token: 0x06003470 RID: 13424 RVA: 0x000115E2 File Offset: 0x0000F7E2
		public void UpdateLastSeen()
		{
		}

		// Token: 0x06003471 RID: 13425 RVA: 0x000115E4 File Offset: 0x0000F7E4
		public void UpdateLastSeenBanner()
		{
		}

		// Token: 0x06003472 RID: 13426 RVA: 0x000115E6 File Offset: 0x0000F7E6
		public int GetWinRecord()
		{
			return 0;
		}

		// Token: 0x06003473 RID: 13427 RVA: 0x000115E9 File Offset: 0x0000F7E9
		public void IncreaseWinRecord()
		{
		}

		// Token: 0x06003474 RID: 13428 RVA: 0x000115EB File Offset: 0x0000F7EB
		public bool IsJoinPopupIntroduced()
		{
			return false;
		}

		// Token: 0x06003475 RID: 13429 RVA: 0x000115EE File Offset: 0x0000F7EE
		public void SetIsJoinPopupIntroduced(bool isJoinPopupIntroduced)
		{
		}

		// Token: 0x04001D93 RID: 7571
		private readonly ISaveLoad<SkyJumpModel> _saveLoad;

		// Token: 0x04001D94 RID: 7572
		private bool _isMarkedForLateUpdate;

		// Token: 0x04001D95 RID: 7573
		private SkyJumpModel _model;

		// Token: 0x04001D96 RID: 7574
		private bool _isDataChangedSinceLastSave;
	}
}
