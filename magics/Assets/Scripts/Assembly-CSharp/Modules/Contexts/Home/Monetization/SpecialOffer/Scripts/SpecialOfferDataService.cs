using System;
using JetBrains.Annotations;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts
{
	// Token: 0x020007C8 RID: 1992
	public class SpecialOfferDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x06003F94 RID: 16276 RVA: 0x00014F10 File Offset: 0x00013110
		public SpecialOfferDataService(ISaveLoad<SpecialOfferDataModel> saveLoad)
		{
		}

		// Token: 0x06003F95 RID: 16277 RVA: 0x00014F18 File Offset: 0x00013118
		public void Initialize()
		{
		}

		// Token: 0x06003F96 RID: 16278 RVA: 0x00014F1A File Offset: 0x0001311A
		public void Dispose()
		{
		}

		// Token: 0x06003F97 RID: 16279 RVA: 0x00014F1C File Offset: 0x0001311C
		public void LateUpdate()
		{
		}

		// Token: 0x06003F98 RID: 16280 RVA: 0x00014F1E File Offset: 0x0001311E
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06003F99 RID: 16281 RVA: 0x00014F21 File Offset: 0x00013121
		public void DataSynced()
		{
		}

		// Token: 0x06003F9A RID: 16282 RVA: 0x00014F23 File Offset: 0x00013123
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06003F9B RID: 16283 RVA: 0x00014F26 File Offset: 0x00013126
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06003F9C RID: 16284 RVA: 0x00014F29 File Offset: 0x00013129
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06003F9D RID: 16285 RVA: 0x00014F2B File Offset: 0x0001312B
		public void DeleteData()
		{
		}

		// Token: 0x06003F9E RID: 16286 RVA: 0x00014F2D File Offset: 0x0001312D
		private void MarkDataForLateUpdate(bool shouldSyncWithBackend)
		{
		}

		// Token: 0x06003F9F RID: 16287 RVA: 0x00014F2F File Offset: 0x0001312F
		public void CacheBackendResponse(SpecialOfferResponse responseData)
		{
		}

		// Token: 0x06003FA0 RID: 16288 RVA: 0x00014F31 File Offset: 0x00013131
		[CanBeNull]
		public SpecialOfferResponse GetCachedBackendResponse()
		{
			return null;
		}

		// Token: 0x06003FA1 RID: 16289 RVA: 0x00014F34 File Offset: 0x00013134
		public void IncrementPopupTriggerCount()
		{
		}

		// Token: 0x06003FA2 RID: 16290 RVA: 0x00014F36 File Offset: 0x00013136
		public void ClearPopupTriggerCount()
		{
		}

		// Token: 0x06003FA3 RID: 16291 RVA: 0x00014F38 File Offset: 0x00013138
		public int GetPopupTriggerCount()
		{
			return 0;
		}

		// Token: 0x06003FA4 RID: 16292 RVA: 0x00014F3B File Offset: 0x0001313B
		public bool IsPurchased()
		{
			return false;
		}

		// Token: 0x06003FA5 RID: 16293 RVA: 0x00014F3E File Offset: 0x0001313E
		public void SetIsPurchased(bool isPurchased)
		{
		}

		// Token: 0x06003FA6 RID: 16294 RVA: 0x00014F40 File Offset: 0x00013140
		public bool IsPopupShown()
		{
			return false;
		}

		// Token: 0x06003FA7 RID: 16295 RVA: 0x00014F43 File Offset: 0x00013143
		public void SetIsPopupShown(bool isShown)
		{
		}

		// Token: 0x06003FA8 RID: 16296 RVA: 0x00014F45 File Offset: 0x00013145
		public void SetPopupTypeForOldSpecialOffer(int popupType)
		{
		}

		// Token: 0x06003FA9 RID: 16297 RVA: 0x00014F47 File Offset: 0x00013147
		public int GetPopupTypeForOldSpecialOffer()
		{
			return 0;
		}

		// Token: 0x0400243D RID: 9277
		private readonly ISaveLoad<SpecialOfferDataModel> _saveLoad;

		// Token: 0x0400243E RID: 9278
		private SpecialOfferDataModel _model;

		// Token: 0x0400243F RID: 9279
		private bool _isMarkedForLateUpdate;

		// Token: 0x04002440 RID: 9280
		private bool _isDataChangedSinceLastSave;
	}
}
