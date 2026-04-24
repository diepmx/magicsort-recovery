using System;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.BroomStreak.Scripts
{
	// Token: 0x02000AF8 RID: 2808
	public class BroomStreakDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x06006017 RID: 24599 RVA: 0x0001F657 File Offset: 0x0001D857
		public BroomStreakDataService(ISaveLoad<BroomStreakModel> saveLoad)
		{
		}

		// Token: 0x06006018 RID: 24600 RVA: 0x0001F65F File Offset: 0x0001D85F
		public void Initialize()
		{
		}

		// Token: 0x06006019 RID: 24601 RVA: 0x0001F661 File Offset: 0x0001D861
		public void Dispose()
		{
		}

		// Token: 0x0600601A RID: 24602 RVA: 0x0001F663 File Offset: 0x0001D863
		public void ClaimEvent()
		{
		}

		// Token: 0x0600601B RID: 24603 RVA: 0x0001F665 File Offset: 0x0001D865
		public void StartNewEvent(BroomStreakEventInfoResponse BroomStreakEventInfoResponse, BroomStreakConfigModel BroomStreakConfigModel)
		{
		}

		// Token: 0x0600601C RID: 24604 RVA: 0x0001F667 File Offset: 0x0001D867
		public string GetEventId()
		{
			return null;
		}

		// Token: 0x0600601D RID: 24605 RVA: 0x0001F66A File Offset: 0x0001D86A
		public bool IsEventCached()
		{
			return false;
		}

		// Token: 0x0600601E RID: 24606 RVA: 0x0001F66D File Offset: 0x0001D86D
		public BroomStreakCache GetCachedEventInfo()
		{
			return null;
		}

		// Token: 0x0600601F RID: 24607 RVA: 0x0001F670 File Offset: 0x0001D870
		public void IncreaseWinCount()
		{
		}

		// Token: 0x06006020 RID: 24608 RVA: 0x0001F672 File Offset: 0x0001D872
		public void SetCircleProgressBarFillRatio(float mainStepFillRatio)
		{
		}

		// Token: 0x06006021 RID: 24609 RVA: 0x0001F674 File Offset: 0x0001D874
		public float GetCachedCircleProgressBarFillRatio()
		{
			return 0f;
		}

		// Token: 0x06006022 RID: 24610 RVA: 0x0001F67B File Offset: 0x0001D87B
		public int GetMaxWinCount()
		{
			return 0;
		}

		// Token: 0x06006023 RID: 24611 RVA: 0x0001F67E File Offset: 0x0001D87E
		public int GetMaxWinCountRecord()
		{
			return 0;
		}

		// Token: 0x06006024 RID: 24612 RVA: 0x0001F681 File Offset: 0x0001D881
		public void FallDownTo(int checkPointWinCount)
		{
		}

		// Token: 0x06006025 RID: 24613 RVA: 0x0001F683 File Offset: 0x0001D883
		public int GetWinCount()
		{
			return 0;
		}

		// Token: 0x06006026 RID: 24614 RVA: 0x0001F686 File Offset: 0x0001D886
		public int GetMaxClaimedStepIndex()
		{
			return 0;
		}

		// Token: 0x06006027 RID: 24615 RVA: 0x0001F689 File Offset: 0x0001D889
		public void SetMaxClaimedStepIndex(int step)
		{
		}

		// Token: 0x06006028 RID: 24616 RVA: 0x0001F68B File Offset: 0x0001D88B
		public int GetLastSeenMaxClaimedStepIndex()
		{
			return 0;
		}

		// Token: 0x06006029 RID: 24617 RVA: 0x0001F68E File Offset: 0x0001D88E
		public int GetLastSeenMaxClaimedStepWinCount()
		{
			return 0;
		}

		// Token: 0x0600602A RID: 24618 RVA: 0x0001F691 File Offset: 0x0001D891
		public void SetLastSeenMaxClaimedStepIndex(int step)
		{
		}

		// Token: 0x0600602B RID: 24619 RVA: 0x0001F693 File Offset: 0x0001D893
		public int GetMaxClaimedCheckPointStepIndex()
		{
			return 0;
		}

		// Token: 0x0600602C RID: 24620 RVA: 0x0001F696 File Offset: 0x0001D896
		public void SetMaxClaimedCheckPointStepIndex(int step)
		{
		}

		// Token: 0x0600602D RID: 24621 RVA: 0x0001F698 File Offset: 0x0001D898
		public int GetMaxClaimedCheckPointWinCount()
		{
			return 0;
		}

		// Token: 0x0600602E RID: 24622 RVA: 0x0001F69B File Offset: 0x0001D89B
		public int GetLastSeenWinCount()
		{
			return 0;
		}

		// Token: 0x0600602F RID: 24623 RVA: 0x0001F69E File Offset: 0x0001D89E
		public int GetLastSeenWinCountBeforeFallDown()
		{
			return 0;
		}

		// Token: 0x06006030 RID: 24624 RVA: 0x0001F6A1 File Offset: 0x0001D8A1
		public void MarkEventIntroducedEverInLifeTime()
		{
		}

		// Token: 0x06006031 RID: 24625 RVA: 0x0001F6A3 File Offset: 0x0001D8A3
		public bool IsEventIntroducedEverInLifeTime()
		{
			return false;
		}

		// Token: 0x06006032 RID: 24626 RVA: 0x0001F6A6 File Offset: 0x0001D8A6
		public void MarkEventIntroduced()
		{
		}

		// Token: 0x06006033 RID: 24627 RVA: 0x0001F6A8 File Offset: 0x0001D8A8
		public bool IsIntroduced()
		{
			return false;
		}

		// Token: 0x06006034 RID: 24628 RVA: 0x0001F6AB File Offset: 0x0001D8AB
		public bool IsClaimed()
		{
			return false;
		}

		// Token: 0x06006035 RID: 24629 RVA: 0x0001F6AE File Offset: 0x0001D8AE
		public void SetLastSeenWinCount(int winCount)
		{
		}

		// Token: 0x06006036 RID: 24630 RVA: 0x0001F6B0 File Offset: 0x0001D8B0
		public bool DidUseWinCountChange()
		{
			return false;
		}

		// Token: 0x06006037 RID: 24631 RVA: 0x0001F6B3 File Offset: 0x0001D8B3
		public void DeleteData()
		{
		}

		// Token: 0x06006038 RID: 24632 RVA: 0x0001F6B5 File Offset: 0x0001D8B5
		public void LateUpdate()
		{
		}

		// Token: 0x06006039 RID: 24633 RVA: 0x0001F6B7 File Offset: 0x0001D8B7
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x0600603A RID: 24634 RVA: 0x0001F6B9 File Offset: 0x0001D8B9
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x0600603B RID: 24635 RVA: 0x0001F6BC File Offset: 0x0001D8BC
		public void DataSynced()
		{
		}

		// Token: 0x0600603C RID: 24636 RVA: 0x0001F6BE File Offset: 0x0001D8BE
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x0600603D RID: 24637 RVA: 0x0001F6C1 File Offset: 0x0001D8C1
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x0600603E RID: 24638 RVA: 0x0001F6C4 File Offset: 0x0001D8C4
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x040037A7 RID: 14247
		private ISaveLoad<BroomStreakModel> _saveLoad;

		// Token: 0x040037A8 RID: 14248
		private bool _isMarkedForLateUpdate;

		// Token: 0x040037A9 RID: 14249
		private bool _isDataChangedSinceLastSave;

		// Token: 0x040037AA RID: 14250
		private BroomStreakModel _model;
	}
}
