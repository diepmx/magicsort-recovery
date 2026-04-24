using System;
using JetBrains.Annotations;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts
{
	// Token: 0x02000821 RID: 2081
	public class ChooseOneSpecialOfferDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x060042CD RID: 17101 RVA: 0x000160D7 File Offset: 0x000142D7
		public ChooseOneSpecialOfferDataService(ISaveLoad<ChooseOneSpecialOfferDataModel> saveLoad)
		{
		}

		// Token: 0x060042CE RID: 17102 RVA: 0x000160DF File Offset: 0x000142DF
		public void Initialize()
		{
		}

		// Token: 0x060042CF RID: 17103 RVA: 0x000160E1 File Offset: 0x000142E1
		public void Dispose()
		{
		}

		// Token: 0x060042D0 RID: 17104 RVA: 0x000160E3 File Offset: 0x000142E3
		public void LateUpdate()
		{
		}

		// Token: 0x060042D1 RID: 17105 RVA: 0x000160E5 File Offset: 0x000142E5
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x060042D2 RID: 17106 RVA: 0x000160E8 File Offset: 0x000142E8
		public void DataSynced()
		{
		}

		// Token: 0x060042D3 RID: 17107 RVA: 0x000160EA File Offset: 0x000142EA
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x060042D4 RID: 17108 RVA: 0x000160ED File Offset: 0x000142ED
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x060042D5 RID: 17109 RVA: 0x000160F0 File Offset: 0x000142F0
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x060042D6 RID: 17110 RVA: 0x000160F2 File Offset: 0x000142F2
		public void DeleteData()
		{
		}

		// Token: 0x060042D7 RID: 17111 RVA: 0x000160F4 File Offset: 0x000142F4
		private void MarkDataForLateUpdate(bool shouldSyncWithBackend)
		{
		}

		// Token: 0x060042D8 RID: 17112 RVA: 0x000160F6 File Offset: 0x000142F6
		public void CacheBackendResponse(ChooseOneSpecialOfferResponse responseData)
		{
		}

		// Token: 0x060042D9 RID: 17113 RVA: 0x000160F8 File Offset: 0x000142F8
		[CanBeNull]
		public ChooseOneSpecialOfferResponse GetCachedBackendResponse()
		{
			return null;
		}

		// Token: 0x060042DA RID: 17114 RVA: 0x000160FB File Offset: 0x000142FB
		public void IncrementPopupTriggerCount()
		{
		}

		// Token: 0x060042DB RID: 17115 RVA: 0x000160FD File Offset: 0x000142FD
		public void ClearPopupTriggerCount()
		{
		}

		// Token: 0x060042DC RID: 17116 RVA: 0x000160FF File Offset: 0x000142FF
		public int GetPopupTriggerCount()
		{
			return 0;
		}

		// Token: 0x060042DD RID: 17117 RVA: 0x00016102 File Offset: 0x00014302
		public bool IsPurchased()
		{
			return false;
		}

		// Token: 0x060042DE RID: 17118 RVA: 0x00016105 File Offset: 0x00014305
		public void SetIsPurchased(bool isPurchased)
		{
		}

		// Token: 0x060042DF RID: 17119 RVA: 0x00016107 File Offset: 0x00014307
		public bool IsPopupShown()
		{
			return false;
		}

		// Token: 0x060042E0 RID: 17120 RVA: 0x0001610A File Offset: 0x0001430A
		public void SetIsPopupShown(bool isShown)
		{
		}

		// Token: 0x040025FD RID: 9725
		private readonly ISaveLoad<ChooseOneSpecialOfferDataModel> _saveLoad;

		// Token: 0x040025FE RID: 9726
		private ChooseOneSpecialOfferDataModel _model;

		// Token: 0x040025FF RID: 9727
		private bool _isMarkedForLateUpdate;

		// Token: 0x04002600 RID: 9728
		private bool _isDataChangedSinceLastSave;
	}
}
