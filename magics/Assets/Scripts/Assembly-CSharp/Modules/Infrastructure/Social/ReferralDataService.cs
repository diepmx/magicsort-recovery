using System;
using System.Collections.Generic;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000E2 RID: 226
	public class ReferralDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x060005E9 RID: 1513 RVA: 0x00003606 File Offset: 0x00001806
		public ReferralDataService(ISaveLoad<ReferralDataModel> saveLoad)
		{
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0000360E File Offset: 0x0000180E
		public void Initialize()
		{
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00003610 File Offset: 0x00001810
		public void Dispose()
		{
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00003612 File Offset: 0x00001812
		public void LateUpdate()
		{
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x00003614 File Offset: 0x00001814
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x00003617 File Offset: 0x00001817
		public void DataSynced()
		{
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x00003619 File Offset: 0x00001819
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0000361C File Offset: 0x0000181C
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0000361F File Offset: 0x0000181F
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00003621 File Offset: 0x00001821
		public void DeleteData()
		{
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00003623 File Offset: 0x00001823
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00003625 File Offset: 0x00001825
		public string GetReferrerId()
		{
			return null;
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x00003628 File Offset: 0x00001828
		public bool IsReferralRegistered()
		{
			return false;
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0000362B File Offset: 0x0000182B
		public void ReferralRegistered(string referrerId)
		{
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0000362D File Offset: 0x0000182D
		public void ReachedMilestone()
		{
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0000362F File Offset: 0x0000182F
		public bool DidReachMilestone()
		{
			return false;
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00003632 File Offset: 0x00001832
		public void AddToClaimedRewards(List<ReferralRewardItem> rewards)
		{
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x00003634 File Offset: 0x00001834
		public bool RewardClaimed(ReferralRewardItem reward)
		{
			return false;
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00003637 File Offset: 0x00001837
		public int GetClaimedRewardsCount()
		{
			return 0;
		}

		// Token: 0x04000332 RID: 818
		private readonly ISaveLoad<ReferralDataModel> _saveLoad;

		// Token: 0x04000333 RID: 819
		private bool _isMarkedForLateUpdate;

		// Token: 0x04000334 RID: 820
		private bool _isDataChangedSinceLastSave;

		// Token: 0x04000335 RID: 821
		private ReferralDataModel _model;
	}
}
