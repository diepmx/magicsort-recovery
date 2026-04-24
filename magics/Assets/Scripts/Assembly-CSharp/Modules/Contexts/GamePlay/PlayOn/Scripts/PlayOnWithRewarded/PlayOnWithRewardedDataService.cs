using System;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.GamePlay.PlayOn.Scripts.PlayOnWithRewarded
{
	// Token: 0x02000347 RID: 839
	public class PlayOnWithRewardedDataService : IService, IInitializable, IDisposable, ISyncable, ILateUpdate, IDeletable
	{
		// Token: 0x06001138 RID: 4408 RVA: 0x00006441 File Offset: 0x00004641
		public PlayOnWithRewardedDataService(ISaveLoad<PlayOnWithRewardedDataModel> saveLoad)
		{
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x00006449 File Offset: 0x00004649
		public void Initialize()
		{
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x0000644B File Offset: 0x0000464B
		public void Dispose()
		{
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x0000644D File Offset: 0x0000464D
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x00006450 File Offset: 0x00004650
		public void DataSynced()
		{
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x00006452 File Offset: 0x00004652
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x00006455 File Offset: 0x00004655
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x00006458 File Offset: 0x00004658
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x0000645A File Offset: 0x0000465A
		public void LateUpdate()
		{
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x0000645C File Offset: 0x0000465C
		public void DeleteData()
		{
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x0000645E File Offset: 0x0000465E
		private void MarkForLateUpdate(bool shouldSyncWithBackend)
		{
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x00006460 File Offset: 0x00004660
		public int GetCurrentWatchRewardedCount()
		{
			return 0;
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x00006463 File Offset: 0x00004663
		public void IncreaseWatchedRewardedCount()
		{
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x00006465 File Offset: 0x00004665
		public void SetLastWatchTime(DateTime time)
		{
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x00028384 File Offset: 0x00026584
		public DateTime GetLastUsedTime()
		{
			return default(DateTime);
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x00006467 File Offset: 0x00004667
		public void ResetWatchCount(DateTime now)
		{
		}

		// Token: 0x04000991 RID: 2449
		private PlayOnWithRewardedDataModel _model;

		// Token: 0x04000992 RID: 2450
		private ISaveLoad<PlayOnWithRewardedDataModel> _saveLoad;

		// Token: 0x04000993 RID: 2451
		private bool _isMarkedForLateUpdate;

		// Token: 0x04000994 RID: 2452
		private bool _isDataChangedSinceLastSave;
	}
}
