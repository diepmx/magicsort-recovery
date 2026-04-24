using System;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts
{
	// Token: 0x020004F4 RID: 1268
	public class TowerWinStreakDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x0600252F RID: 9519 RVA: 0x0000CA4F File Offset: 0x0000AC4F
		public TowerWinStreakDataService(ISaveLoad<TowerWinStreakModel> saveLoad)
		{
		}

		// Token: 0x06002530 RID: 9520 RVA: 0x0000CA57 File Offset: 0x0000AC57
		public void Initialize()
		{
		}

		// Token: 0x06002531 RID: 9521 RVA: 0x0000CA59 File Offset: 0x0000AC59
		public void Dispose()
		{
		}

		// Token: 0x06002532 RID: 9522 RVA: 0x0000CA5B File Offset: 0x0000AC5B
		public void ClaimEvent()
		{
		}

		// Token: 0x06002533 RID: 9523 RVA: 0x0000CA5D File Offset: 0x0000AC5D
		public void StartNewEvent(TowerWinStreakEventInfoResponse towerWinStreakEventInfoResponse, TowerWinStreakConfigModel towerWinStreakConfigModel)
		{
		}

		// Token: 0x06002534 RID: 9524 RVA: 0x0000CA5F File Offset: 0x0000AC5F
		public string GetEventId()
		{
			return null;
		}

		// Token: 0x06002535 RID: 9525 RVA: 0x0000CA62 File Offset: 0x0000AC62
		public bool IsEventCached()
		{
			return false;
		}

		// Token: 0x06002536 RID: 9526 RVA: 0x0000CA65 File Offset: 0x0000AC65
		public TowerWinStreakCache GetCachedEventInfo()
		{
			return null;
		}

		// Token: 0x06002537 RID: 9527 RVA: 0x0000CA68 File Offset: 0x0000AC68
		public void IncreaseWinCount()
		{
		}

		// Token: 0x06002538 RID: 9528 RVA: 0x0000CA6A File Offset: 0x0000AC6A
		public void SetCircleProgressBarFillRatio(float mainStepFillRatio)
		{
		}

		// Token: 0x06002539 RID: 9529 RVA: 0x0000CA6C File Offset: 0x0000AC6C
		public float GetCachedCircleProgressBarFillRatio()
		{
			return 0f;
		}

		// Token: 0x0600253A RID: 9530 RVA: 0x0000CA73 File Offset: 0x0000AC73
		public int GetMaxWinCount()
		{
			return 0;
		}

		// Token: 0x0600253B RID: 9531 RVA: 0x0000CA76 File Offset: 0x0000AC76
		public int GetMaxWinCountRecord()
		{
			return 0;
		}

		// Token: 0x0600253C RID: 9532 RVA: 0x0000CA79 File Offset: 0x0000AC79
		public void ResetWinStreak()
		{
		}

		// Token: 0x0600253D RID: 9533 RVA: 0x0000CA7B File Offset: 0x0000AC7B
		public int GetWinCount()
		{
			return 0;
		}

		// Token: 0x0600253E RID: 9534 RVA: 0x0000CA7E File Offset: 0x0000AC7E
		public int GetLastSeenWinCount()
		{
			return 0;
		}

		// Token: 0x0600253F RID: 9535 RVA: 0x0000CA81 File Offset: 0x0000AC81
		public int GetLastSeenWinCountBeforeReset()
		{
			return 0;
		}

		// Token: 0x06002540 RID: 9536 RVA: 0x0000CA84 File Offset: 0x0000AC84
		public void MarkEventIntroducedEverInLifeTime()
		{
		}

		// Token: 0x06002541 RID: 9537 RVA: 0x0000CA86 File Offset: 0x0000AC86
		public bool IsEventIntroducedEverInLifeTime()
		{
			return false;
		}

		// Token: 0x06002542 RID: 9538 RVA: 0x0000CA89 File Offset: 0x0000AC89
		public void MarkEventIntroduced()
		{
		}

		// Token: 0x06002543 RID: 9539 RVA: 0x0000CA8B File Offset: 0x0000AC8B
		public bool IsIntroduced()
		{
			return false;
		}

		// Token: 0x06002544 RID: 9540 RVA: 0x0000CA8E File Offset: 0x0000AC8E
		public bool IsClaimed()
		{
			return false;
		}

		// Token: 0x06002545 RID: 9541 RVA: 0x0000CA91 File Offset: 0x0000AC91
		public void SetLastSeenWinCount(int winCount)
		{
		}

		// Token: 0x06002546 RID: 9542 RVA: 0x0000CA93 File Offset: 0x0000AC93
		public bool DidUseWinCountChange()
		{
			return false;
		}

		// Token: 0x06002547 RID: 9543 RVA: 0x0000CA96 File Offset: 0x0000AC96
		public void DeleteData()
		{
		}

		// Token: 0x06002548 RID: 9544 RVA: 0x0000CA98 File Offset: 0x0000AC98
		public void LateUpdate()
		{
		}

		// Token: 0x06002549 RID: 9545 RVA: 0x0000CA9A File Offset: 0x0000AC9A
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x0600254A RID: 9546 RVA: 0x0000CA9C File Offset: 0x0000AC9C
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x0600254B RID: 9547 RVA: 0x0000CA9F File Offset: 0x0000AC9F
		public void DataSynced()
		{
		}

		// Token: 0x0600254C RID: 9548 RVA: 0x0000CAA1 File Offset: 0x0000ACA1
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x0600254D RID: 9549 RVA: 0x0000CAA4 File Offset: 0x0000ACA4
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x0600254E RID: 9550 RVA: 0x0000CAA7 File Offset: 0x0000ACA7
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x040013EF RID: 5103
		private ISaveLoad<TowerWinStreakModel> _saveLoad;

		// Token: 0x040013F0 RID: 5104
		private bool _isMarkedForLateUpdate;

		// Token: 0x040013F1 RID: 5105
		private bool _isDataChangedSinceLastSave;

		// Token: 0x040013F2 RID: 5106
		private TowerWinStreakModel _model;
	}
}
