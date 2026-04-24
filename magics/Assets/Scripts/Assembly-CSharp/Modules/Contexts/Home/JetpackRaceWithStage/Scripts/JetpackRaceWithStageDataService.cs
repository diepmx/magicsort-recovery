using System;
using JetBrains.Annotations;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts
{
	// Token: 0x0200097B RID: 2427
	public class JetpackRaceWithStageDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x060050F8 RID: 20728 RVA: 0x0001A6B4 File Offset: 0x000188B4
		public JetpackRaceWithStageDataService(ISaveLoad<JetpackRaceWithStageModel> saveLoad)
		{
		}

		// Token: 0x060050F9 RID: 20729 RVA: 0x0001A6BC File Offset: 0x000188BC
		public void Initialize()
		{
		}

		// Token: 0x060050FA RID: 20730 RVA: 0x0001A6BE File Offset: 0x000188BE
		public void Dispose()
		{
		}

		// Token: 0x060050FB RID: 20731 RVA: 0x0001A6C0 File Offset: 0x000188C0
		public void LateUpdate()
		{
		}

		// Token: 0x060050FC RID: 20732 RVA: 0x0001A6C2 File Offset: 0x000188C2
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x060050FD RID: 20733 RVA: 0x0001A6C5 File Offset: 0x000188C5
		public void DataSynced()
		{
		}

		// Token: 0x060050FE RID: 20734 RVA: 0x0001A6C7 File Offset: 0x000188C7
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x060050FF RID: 20735 RVA: 0x0001A6CA File Offset: 0x000188CA
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06005100 RID: 20736 RVA: 0x0001A6CD File Offset: 0x000188CD
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06005101 RID: 20737 RVA: 0x0001A6CF File Offset: 0x000188CF
		public void DeleteData()
		{
		}

		// Token: 0x06005102 RID: 20738 RVA: 0x0001A6D1 File Offset: 0x000188D1
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x06005103 RID: 20739 RVA: 0x0001A6D3 File Offset: 0x000188D3
		public void ResetScore()
		{
		}

		// Token: 0x06005104 RID: 20740 RVA: 0x0001A6D5 File Offset: 0x000188D5
		public void IncreaseScore()
		{
		}

		// Token: 0x06005105 RID: 20741 RVA: 0x0001A6D7 File Offset: 0x000188D7
		public int GetScore()
		{
			return 0;
		}

		// Token: 0x06005106 RID: 20742 RVA: 0x0001A6DA File Offset: 0x000188DA
		public int GetLastSeenScore()
		{
			return 0;
		}

		// Token: 0x06005107 RID: 20743 RVA: 0x0001A6DD File Offset: 0x000188DD
		public bool IsEventIntroducedEverInLifeTime()
		{
			return false;
		}

		// Token: 0x06005108 RID: 20744 RVA: 0x0001A6E0 File Offset: 0x000188E0
		public bool IsStreakDisabledPopupShowedEverInLifeTime()
		{
			return false;
		}

		// Token: 0x06005109 RID: 20745 RVA: 0x0001A6E3 File Offset: 0x000188E3
		public void MarkEventIntroduced()
		{
		}

		// Token: 0x0600510A RID: 20746 RVA: 0x0001A6E5 File Offset: 0x000188E5
		public void MarkStreakDisabledIntroduced()
		{
		}

		// Token: 0x0600510B RID: 20747 RVA: 0x0001A6E7 File Offset: 0x000188E7
		public void SetClaimedLocally(bool status)
		{
		}

		// Token: 0x0600510C RID: 20748 RVA: 0x0001A6E9 File Offset: 0x000188E9
		[CanBeNull]
		public JetpackRaceWithStageCacheModel GetCachedRace()
		{
			return null;
		}

		// Token: 0x0600510D RID: 20749 RVA: 0x0001A6EC File Offset: 0x000188EC
		public void CacheRace(JetpackRaceWithStageCacheModel cacheModel)
		{
		}

		// Token: 0x0600510E RID: 20750 RVA: 0x0001A6EE File Offset: 0x000188EE
		public void IncreaseLastStageWinCount()
		{
		}

		// Token: 0x0600510F RID: 20751 RVA: 0x0001A6F0 File Offset: 0x000188F0
		public void ResetLastStageWinCount()
		{
		}

		// Token: 0x06005110 RID: 20752 RVA: 0x0001A6F2 File Offset: 0x000188F2
		public void UpdateLastSeen()
		{
		}

		// Token: 0x06005111 RID: 20753 RVA: 0x0001A6F4 File Offset: 0x000188F4
		public void UpdateLastSeenBanner()
		{
		}

		// Token: 0x06005112 RID: 20754 RVA: 0x0001A6F6 File Offset: 0x000188F6
		public void IncreaseWinRecord()
		{
		}

		// Token: 0x06005113 RID: 20755 RVA: 0x0001A6F8 File Offset: 0x000188F8
		public int GetWinRecord()
		{
			return 0;
		}

		// Token: 0x06005114 RID: 20756 RVA: 0x0001A6FB File Offset: 0x000188FB
		public bool IsJoinPopupIntroduced()
		{
			return false;
		}

		// Token: 0x06005115 RID: 20757 RVA: 0x0001A6FE File Offset: 0x000188FE
		public void SetIsJoinPopupIntroduced(bool isJoinPopupIntroduced)
		{
		}

		// Token: 0x06005116 RID: 20758 RVA: 0x0001A700 File Offset: 0x00018900
		public void SetHasUsedLimitlessLife(bool hasUsedLimitlessLife)
		{
		}

		// Token: 0x06005117 RID: 20759 RVA: 0x0001A702 File Offset: 0x00018902
		public bool HasUsedLimitlessLife()
		{
			return false;
		}

		// Token: 0x06005118 RID: 20760 RVA: 0x0001A705 File Offset: 0x00018905
		public int GetLastStageWinCount()
		{
			return 0;
		}

		// Token: 0x06005119 RID: 20761 RVA: 0x0001A708 File Offset: 0x00018908
		public long GetNextRaceFinishTime()
		{
			return 0L;
		}

		// Token: 0x0600511A RID: 20762 RVA: 0x0001A70C File Offset: 0x0001890C
		public void SetNextRaceFinishTime(long nextRaceFinishTime)
		{
		}

		// Token: 0x04002EA8 RID: 11944
		private readonly ISaveLoad<JetpackRaceWithStageModel> _saveLoad;

		// Token: 0x04002EA9 RID: 11945
		private bool _isMarkedForLateUpdate;

		// Token: 0x04002EAA RID: 11946
		private bool _isDataChangedSinceLastSave;

		// Token: 0x04002EAB RID: 11947
		private JetpackRaceWithStageModel _model;
	}
}
