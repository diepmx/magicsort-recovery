using System;
using JetBrains.Annotations;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.JetpackRace.Scripts
{
	// Token: 0x020009AA RID: 2474
	public class JetpackRaceDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x06005342 RID: 21314 RVA: 0x0001B31D File Offset: 0x0001951D
		public JetpackRaceDataService(ISaveLoad<JetpackRaceModel> saveLoad)
		{
		}

		// Token: 0x06005343 RID: 21315 RVA: 0x0001B325 File Offset: 0x00019525
		public void Initialize()
		{
		}

		// Token: 0x06005344 RID: 21316 RVA: 0x0001B327 File Offset: 0x00019527
		public void Dispose()
		{
		}

		// Token: 0x06005345 RID: 21317 RVA: 0x0001B329 File Offset: 0x00019529
		public void LateUpdate()
		{
		}

		// Token: 0x06005346 RID: 21318 RVA: 0x0001B32B File Offset: 0x0001952B
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06005347 RID: 21319 RVA: 0x0001B32E File Offset: 0x0001952E
		public void DataSynced()
		{
		}

		// Token: 0x06005348 RID: 21320 RVA: 0x0001B330 File Offset: 0x00019530
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06005349 RID: 21321 RVA: 0x0001B333 File Offset: 0x00019533
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x0600534A RID: 21322 RVA: 0x0001B336 File Offset: 0x00019536
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x0600534B RID: 21323 RVA: 0x0001B338 File Offset: 0x00019538
		public void DeleteData()
		{
		}

		// Token: 0x0600534C RID: 21324 RVA: 0x0001B33A File Offset: 0x0001953A
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x0600534D RID: 21325 RVA: 0x0001B33C File Offset: 0x0001953C
		public void ResetScore()
		{
		}

		// Token: 0x0600534E RID: 21326 RVA: 0x0001B33E File Offset: 0x0001953E
		public void IncreaseScore()
		{
		}

		// Token: 0x0600534F RID: 21327 RVA: 0x0001B340 File Offset: 0x00019540
		public int GetScore()
		{
			return 0;
		}

		// Token: 0x06005350 RID: 21328 RVA: 0x0001B343 File Offset: 0x00019543
		public int GetLastSeenScore()
		{
			return 0;
		}

		// Token: 0x06005351 RID: 21329 RVA: 0x0001B346 File Offset: 0x00019546
		public bool IsEventIntroducedEverInLifeTime()
		{
			return false;
		}

		// Token: 0x06005352 RID: 21330 RVA: 0x0001B349 File Offset: 0x00019549
		public void MarkEventIntroduced()
		{
		}

		// Token: 0x06005353 RID: 21331 RVA: 0x0001B34B File Offset: 0x0001954B
		public void SetClaimedLocally()
		{
		}

		// Token: 0x06005354 RID: 21332 RVA: 0x0001B34D File Offset: 0x0001954D
		[CanBeNull]
		public JetPackRaceCacheModel GetCachedRace()
		{
			return null;
		}

		// Token: 0x06005355 RID: 21333 RVA: 0x0001B350 File Offset: 0x00019550
		public void CacheRace(JetPackRaceCacheModel cacheModel)
		{
		}

		// Token: 0x06005356 RID: 21334 RVA: 0x0001B352 File Offset: 0x00019552
		public void UpdateLastSeen()
		{
		}

		// Token: 0x06005357 RID: 21335 RVA: 0x0001B354 File Offset: 0x00019554
		public void UpdateLastSeenBanner()
		{
		}

		// Token: 0x06005358 RID: 21336 RVA: 0x0001B356 File Offset: 0x00019556
		public void IncreaseWinRecord()
		{
		}

		// Token: 0x06005359 RID: 21337 RVA: 0x0001B358 File Offset: 0x00019558
		public int GetWinRecord()
		{
			return 0;
		}

		// Token: 0x0600535A RID: 21338 RVA: 0x0001B35B File Offset: 0x0001955B
		public bool IsJoinPopupIntroduced()
		{
			return false;
		}

		// Token: 0x0600535B RID: 21339 RVA: 0x0001B35E File Offset: 0x0001955E
		public void SetIsJoinPopupIntroduced(bool isJoinPopupIntroduced)
		{
		}

		// Token: 0x0600535C RID: 21340 RVA: 0x0001B360 File Offset: 0x00019560
		public void SetHasUsedLimitlessLife(bool hasUsedLimitlessLife)
		{
		}

		// Token: 0x0600535D RID: 21341 RVA: 0x0001B362 File Offset: 0x00019562
		public bool HasUsedLimitlessLife()
		{
			return false;
		}

		// Token: 0x04002FE4 RID: 12260
		private readonly ISaveLoad<JetpackRaceModel> _saveLoad;

		// Token: 0x04002FE5 RID: 12261
		private bool _isMarkedForLateUpdate;

		// Token: 0x04002FE6 RID: 12262
		private bool _isDataChangedSinceLastSave;

		// Token: 0x04002FE7 RID: 12263
		private JetpackRaceModel _model;
	}
}
