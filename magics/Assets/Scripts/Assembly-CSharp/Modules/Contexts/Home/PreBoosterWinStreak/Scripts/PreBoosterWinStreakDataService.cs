using System;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.PreBoosterWinStreak.Scripts
{
	// Token: 0x0200074F RID: 1871
	public class PreBoosterWinStreakDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x06003ABD RID: 15037 RVA: 0x0001360B File Offset: 0x0001180B
		public PreBoosterWinStreakDataService(ISaveLoad<PreBoosterWinStreakModel> saveLoad)
		{
		}

		// Token: 0x06003ABE RID: 15038 RVA: 0x00013613 File Offset: 0x00011813
		public void Initialize()
		{
		}

		// Token: 0x06003ABF RID: 15039 RVA: 0x00013615 File Offset: 0x00011815
		public bool HasWinStreak()
		{
			return false;
		}

		// Token: 0x06003AC0 RID: 15040 RVA: 0x00013618 File Offset: 0x00011818
		public void IncreaseWinStreak()
		{
		}

		// Token: 0x06003AC1 RID: 15041 RVA: 0x0001361A File Offset: 0x0001181A
		public int GetWinStreakCount()
		{
			return 0;
		}

		// Token: 0x06003AC2 RID: 15042 RVA: 0x0001361D File Offset: 0x0001181D
		public void ResetStreakCount()
		{
		}

		// Token: 0x06003AC3 RID: 15043 RVA: 0x0001361F File Offset: 0x0001181F
		public void Dispose()
		{
		}

		// Token: 0x06003AC4 RID: 15044 RVA: 0x00013621 File Offset: 0x00011821
		public void LateUpdate()
		{
		}

		// Token: 0x06003AC5 RID: 15045 RVA: 0x00013623 File Offset: 0x00011823
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x06003AC6 RID: 15046 RVA: 0x00013625 File Offset: 0x00011825
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06003AC7 RID: 15047 RVA: 0x00013628 File Offset: 0x00011828
		public void DataSynced()
		{
		}

		// Token: 0x06003AC8 RID: 15048 RVA: 0x0001362A File Offset: 0x0001182A
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06003AC9 RID: 15049 RVA: 0x0001362D File Offset: 0x0001182D
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06003ACA RID: 15050 RVA: 0x00013630 File Offset: 0x00011830
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06003ACB RID: 15051 RVA: 0x00013632 File Offset: 0x00011832
		public void DeleteData()
		{
		}

		// Token: 0x040021BC RID: 8636
		private PreBoosterWinStreakModel _model;

		// Token: 0x040021BD RID: 8637
		private ISaveLoad<PreBoosterWinStreakModel> _saveLoad;

		// Token: 0x040021BE RID: 8638
		private bool _isMarkedForLateUpdate;

		// Token: 0x040021BF RID: 8639
		private bool _isDataChangedSinceLastSave;
	}
}
