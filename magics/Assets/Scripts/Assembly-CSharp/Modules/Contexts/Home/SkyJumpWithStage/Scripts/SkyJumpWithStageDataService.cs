using System;
using JetBrains.Annotations;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x02000671 RID: 1649
	public class SkyJumpWithStageDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, IDeletable, ISyncable
	{
		// Token: 0x06003179 RID: 12665 RVA: 0x00010517 File Offset: 0x0000E717
		public SkyJumpWithStageDataService(ISaveLoad<SkyJumpWithStageModel> saveLoad)
		{
		}

		// Token: 0x0600317A RID: 12666 RVA: 0x0001051F File Offset: 0x0000E71F
		public void Initialize()
		{
		}

		// Token: 0x0600317B RID: 12667 RVA: 0x00010521 File Offset: 0x0000E721
		public void Dispose()
		{
		}

		// Token: 0x0600317C RID: 12668 RVA: 0x00010523 File Offset: 0x0000E723
		public void LateUpdate()
		{
		}

		// Token: 0x0600317D RID: 12669 RVA: 0x00010525 File Offset: 0x0000E725
		public void DeleteData()
		{
		}

		// Token: 0x0600317E RID: 12670 RVA: 0x00010527 File Offset: 0x0000E727
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x0600317F RID: 12671 RVA: 0x00010529 File Offset: 0x0000E729
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06003180 RID: 12672 RVA: 0x0001052C File Offset: 0x0000E72C
		public void DataSynced()
		{
		}

		// Token: 0x06003181 RID: 12673 RVA: 0x0001052E File Offset: 0x0000E72E
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06003182 RID: 12674 RVA: 0x00010531 File Offset: 0x0000E731
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06003183 RID: 12675 RVA: 0x00010534 File Offset: 0x0000E734
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06003184 RID: 12676 RVA: 0x00010536 File Offset: 0x0000E736
		public void Fall()
		{
		}

		// Token: 0x06003185 RID: 12677 RVA: 0x00010538 File Offset: 0x0000E738
		public void IncreaseScore()
		{
		}

		// Token: 0x06003186 RID: 12678 RVA: 0x0001053A File Offset: 0x0000E73A
		public int GetScore()
		{
			return 0;
		}

		// Token: 0x06003187 RID: 12679 RVA: 0x0001053D File Offset: 0x0000E73D
		public int GetLastSeenScore()
		{
			return 0;
		}

		// Token: 0x06003188 RID: 12680 RVA: 0x00010540 File Offset: 0x0000E740
		public bool IsEventIntroducedEverInLifeTime()
		{
			return false;
		}

		// Token: 0x06003189 RID: 12681 RVA: 0x00010543 File Offset: 0x0000E743
		public void MarkEventIntroduced()
		{
		}

		// Token: 0x0600318A RID: 12682 RVA: 0x00010545 File Offset: 0x0000E745
		public void SetClaimedLocally()
		{
		}

		// Token: 0x0600318B RID: 12683 RVA: 0x00010547 File Offset: 0x0000E747
		[CanBeNull]
		public SkyJumpWithStageCacheModel GetCachedRace()
		{
			return null;
		}

		// Token: 0x0600318C RID: 12684 RVA: 0x0001054A File Offset: 0x0000E74A
		public void CacheRace(SkyJumpWithStageCacheModel cacheModel)
		{
		}

		// Token: 0x0600318D RID: 12685 RVA: 0x0001054C File Offset: 0x0000E74C
		public void UpdateLastSeen()
		{
		}

		// Token: 0x0600318E RID: 12686 RVA: 0x0001054E File Offset: 0x0000E74E
		public void UpdateLastSeenBanner()
		{
		}

		// Token: 0x0600318F RID: 12687 RVA: 0x00010550 File Offset: 0x0000E750
		public int GetWinRecord()
		{
			return 0;
		}

		// Token: 0x06003190 RID: 12688 RVA: 0x00010553 File Offset: 0x0000E753
		public void IncreaseWinRecord()
		{
		}

		// Token: 0x06003191 RID: 12689 RVA: 0x00010555 File Offset: 0x0000E755
		public bool IsJoinPopupIntroduced()
		{
			return false;
		}

		// Token: 0x06003192 RID: 12690 RVA: 0x00010558 File Offset: 0x0000E758
		public void SetIsJoinPopupIntroduced(bool isJoinPopupIntroduced)
		{
		}

		// Token: 0x04001C07 RID: 7175
		private readonly ISaveLoad<SkyJumpWithStageModel> _saveLoad;

		// Token: 0x04001C08 RID: 7176
		private bool _isMarkedForLateUpdate;

		// Token: 0x04001C09 RID: 7177
		private SkyJumpWithStageModel _model;

		// Token: 0x04001C0A RID: 7178
		private bool _isDataChangedSinceLastSave;
	}
}
