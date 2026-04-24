using System;
using JetBrains.Annotations;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.WatchAndWin.Scripts
{
	// Token: 0x02000777 RID: 1911
	public class WatchAndWinDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, IDeletable
	{
		// Token: 0x06003C39 RID: 15417 RVA: 0x00013D3A File Offset: 0x00011F3A
		public WatchAndWinDataService(ISaveLoad<WatchAndWinModel> saveLoad)
		{
		}

		// Token: 0x06003C3A RID: 15418 RVA: 0x00013D42 File Offset: 0x00011F42
		public void Initialize()
		{
		}

		// Token: 0x06003C3B RID: 15419 RVA: 0x00013D44 File Offset: 0x00011F44
		public void Dispose()
		{
		}

		// Token: 0x06003C3C RID: 15420 RVA: 0x00013D46 File Offset: 0x00011F46
		public void LateUpdate()
		{
		}

		// Token: 0x06003C3D RID: 15421 RVA: 0x00013D48 File Offset: 0x00011F48
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06003C3E RID: 15422 RVA: 0x00013D4B File Offset: 0x00011F4B
		public void DataSynced()
		{
		}

		// Token: 0x06003C3F RID: 15423 RVA: 0x00013D4D File Offset: 0x00011F4D
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06003C40 RID: 15424 RVA: 0x00013D50 File Offset: 0x00011F50
		public void DeleteData()
		{
		}

		// Token: 0x06003C41 RID: 15425 RVA: 0x00013D52 File Offset: 0x00011F52
		private void MarkDataForLateUpdate(bool shouldSyncWithBackend)
		{
		}

		// Token: 0x06003C42 RID: 15426 RVA: 0x00013D54 File Offset: 0x00011F54
		public void CacheBackendResponse(WatchAndWinResponse responseData)
		{
		}

		// Token: 0x06003C43 RID: 15427 RVA: 0x00013D56 File Offset: 0x00011F56
		[CanBeNull]
		public WatchAndWinResponse GetCachedBackendResponse()
		{
			return null;
		}

		// Token: 0x06003C44 RID: 15428 RVA: 0x00013D59 File Offset: 0x00011F59
		public void IncrementPopupTriggerCount()
		{
		}

		// Token: 0x06003C45 RID: 15429 RVA: 0x00013D5B File Offset: 0x00011F5B
		public void ClearPopupTriggerCount()
		{
		}

		// Token: 0x06003C46 RID: 15430 RVA: 0x00013D5D File Offset: 0x00011F5D
		public int GetPopupTriggerCount()
		{
			return 0;
		}

		// Token: 0x06003C47 RID: 15431 RVA: 0x00013D60 File Offset: 0x00011F60
		public bool IsPopupShown()
		{
			return false;
		}

		// Token: 0x06003C48 RID: 15432 RVA: 0x00013D63 File Offset: 0x00011F63
		public void SetIsPopupShown(bool isShown)
		{
		}

		// Token: 0x06003C49 RID: 15433 RVA: 0x00013D65 File Offset: 0x00011F65
		public void SetAdProgress(int adProgress)
		{
		}

		// Token: 0x06003C4A RID: 15434 RVA: 0x00013D67 File Offset: 0x00011F67
		public int GetAdProgress()
		{
			return 0;
		}

		// Token: 0x04002294 RID: 8852
		private readonly ISaveLoad<WatchAndWinModel> _saveLoad;

		// Token: 0x04002295 RID: 8853
		private WatchAndWinModel _model;

		// Token: 0x04002296 RID: 8854
		private bool _isMarkedForLateUpdate;

		// Token: 0x04002297 RID: 8855
		private bool _isDataChangedSinceLastSave;
	}
}
