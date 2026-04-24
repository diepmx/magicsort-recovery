using System;
using System.Collections.Generic;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts
{
	// Token: 0x02000791 RID: 1937
	public class TreasureDrillDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x06003D32 RID: 15666 RVA: 0x000142BF File Offset: 0x000124BF
		public TreasureDrillDataService(ISaveLoad<TreasureDrillDataModel> saveLoad)
		{
		}

		// Token: 0x06003D33 RID: 15667 RVA: 0x000142C7 File Offset: 0x000124C7
		public void Initialize()
		{
		}

		// Token: 0x06003D34 RID: 15668 RVA: 0x000142C9 File Offset: 0x000124C9
		public void Dispose()
		{
		}

		// Token: 0x06003D35 RID: 15669 RVA: 0x000142CB File Offset: 0x000124CB
		public void LateUpdate()
		{
		}

		// Token: 0x06003D36 RID: 15670 RVA: 0x000142CD File Offset: 0x000124CD
		public void MarkEventIntroducedEverInLifeTime()
		{
		}

		// Token: 0x06003D37 RID: 15671 RVA: 0x000142CF File Offset: 0x000124CF
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06003D38 RID: 15672 RVA: 0x000142D2 File Offset: 0x000124D2
		public void DataSynced()
		{
		}

		// Token: 0x06003D39 RID: 15673 RVA: 0x000142D4 File Offset: 0x000124D4
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06003D3A RID: 15674 RVA: 0x000142D7 File Offset: 0x000124D7
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06003D3B RID: 15675 RVA: 0x000142DA File Offset: 0x000124DA
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06003D3C RID: 15676 RVA: 0x000142DC File Offset: 0x000124DC
		public void DeleteData()
		{
		}

		// Token: 0x06003D3D RID: 15677 RVA: 0x000142DE File Offset: 0x000124DE
		public TreasureDrillCacheModel GetCachedModel()
		{
			return null;
		}

		// Token: 0x06003D3E RID: 15678 RVA: 0x000142E1 File Offset: 0x000124E1
		public void SetIsPurchased(bool isPurchased)
		{
		}

		// Token: 0x06003D3F RID: 15679 RVA: 0x000142E3 File Offset: 0x000124E3
		public int GetLastSeenProgress()
		{
			return 0;
		}

		// Token: 0x06003D40 RID: 15680 RVA: 0x000142E6 File Offset: 0x000124E6
		public void StartNewEvent(TreasureDrillInfoResponse treasureDrillInfoResponse)
		{
		}

		// Token: 0x06003D41 RID: 15681 RVA: 0x000142E8 File Offset: 0x000124E8
		public bool IsClaimed()
		{
			return false;
		}

		// Token: 0x06003D42 RID: 15682 RVA: 0x000142EB File Offset: 0x000124EB
		public bool TryGetClaimableStepIndexes(out List<int> claimableStepIndexList)
		{
			claimableStepIndexList = null;
			return false;
		}

		// Token: 0x06003D43 RID: 15683 RVA: 0x000142F1 File Offset: 0x000124F1
		public bool HasAnyClaimableStep()
		{
			return false;
		}

		// Token: 0x06003D44 RID: 15684 RVA: 0x000142F4 File Offset: 0x000124F4
		public bool CheckStepIsEligibleToClaim(int stepIndex)
		{
			return false;
		}

		// Token: 0x06003D45 RID: 15685 RVA: 0x000142F7 File Offset: 0x000124F7
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x06003D46 RID: 15686 RVA: 0x000142F9 File Offset: 0x000124F9
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x06003D47 RID: 15687 RVA: 0x000142FC File Offset: 0x000124FC
		public int GetProgress()
		{
			return 0;
		}

		// Token: 0x06003D48 RID: 15688 RVA: 0x000142FF File Offset: 0x000124FF
		public void SetStepAsClaimed(TreasureDrillStepModel step)
		{
		}

		// Token: 0x06003D49 RID: 15689 RVA: 0x00014301 File Offset: 0x00012501
		public void ClaimEvent()
		{
		}

		// Token: 0x06003D4A RID: 15690 RVA: 0x00014303 File Offset: 0x00012503
		public bool IncreaseTaskProgressAndGetStepIdIfCompleted(out int stepIdOfCompletedTask)
		{
			stepIdOfCompletedTask = 0;
			return false;
		}

		// Token: 0x06003D4B RID: 15691 RVA: 0x0001430D File Offset: 0x0001250D
		public bool IsPurchased()
		{
			return false;
		}

		// Token: 0x06003D4C RID: 15692 RVA: 0x00014310 File Offset: 0x00012510
		public int GetLastSeenStep()
		{
			return 0;
		}

		// Token: 0x06003D4D RID: 15693 RVA: 0x00014313 File Offset: 0x00012513
		public int GetStep()
		{
			return 0;
		}

		// Token: 0x06003D4E RID: 15694 RVA: 0x00014316 File Offset: 0x00012516
		private bool IsPlayerReachedLastStep()
		{
			return false;
		}

		// Token: 0x06003D4F RID: 15695 RVA: 0x00014319 File Offset: 0x00012519
		private int GetLastStepScore()
		{
			return 0;
		}

		// Token: 0x06003D50 RID: 15696 RVA: 0x0001431C File Offset: 0x0001251C
		private int GetScore()
		{
			return 0;
		}

		// Token: 0x06003D51 RID: 15697 RVA: 0x0001431F File Offset: 0x0001251F
		public bool IsEventIntroducedEverInLifeTime()
		{
			return false;
		}

		// Token: 0x06003D52 RID: 15698 RVA: 0x00014322 File Offset: 0x00012522
		public int GetTotalRewardAmount()
		{
			return 0;
		}

		// Token: 0x06003D53 RID: 15699 RVA: 0x00014325 File Offset: 0x00012525
		public bool HasUnseenCompletedStep()
		{
			return false;
		}

		// Token: 0x06003D54 RID: 15700 RVA: 0x00014328 File Offset: 0x00012528
		public void SyncLastSeen()
		{
		}

		// Token: 0x0400230A RID: 8970
		private readonly ISaveLoad<TreasureDrillDataModel> _saveLoad;

		// Token: 0x0400230B RID: 8971
		private TreasureDrillDataModel _model;

		// Token: 0x0400230C RID: 8972
		private bool _isDataChangedSinceLastSave;

		// Token: 0x0400230D RID: 8973
		private bool _isMarkedForLateUpdate;
	}
}
