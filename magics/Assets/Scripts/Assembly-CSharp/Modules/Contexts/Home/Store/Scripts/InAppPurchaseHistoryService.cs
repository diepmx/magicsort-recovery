using System;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x0200061D RID: 1565
	public class InAppPurchaseHistoryService : IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x06002F0D RID: 12045 RVA: 0x0000F89E File Offset: 0x0000DA9E
		public InAppPurchaseHistoryService(ISaveLoad<InAppPurchaseHistoryModel> saveLoad)
		{
		}

		// Token: 0x06002F0E RID: 12046 RVA: 0x0000F8A6 File Offset: 0x0000DAA6
		public void Initialize()
		{
		}

		// Token: 0x06002F0F RID: 12047 RVA: 0x0000F8A8 File Offset: 0x0000DAA8
		public void RecordInAppPurchase(float dollarEquivalent, bool bundleContainsNoAds)
		{
		}

		// Token: 0x06002F10 RID: 12048 RVA: 0x0000F8AA File Offset: 0x0000DAAA
		private void OnAdsDisabledFromBackend(bool isAdsDisabled)
		{
		}

		// Token: 0x06002F11 RID: 12049 RVA: 0x0000F8AC File Offset: 0x0000DAAC
		public int GetInAppCount()
		{
			return 0;
		}

		// Token: 0x06002F12 RID: 12050 RVA: 0x0000F8AF File Offset: 0x0000DAAF
		public bool IsPayerUser()
		{
			return false;
		}

		// Token: 0x06002F13 RID: 12051 RVA: 0x0000F8B2 File Offset: 0x0000DAB2
		public float GetInAppLtv()
		{
			return 0f;
		}

		// Token: 0x06002F14 RID: 12052 RVA: 0x0000F8B9 File Offset: 0x0000DAB9
		private void SetAdsDisabledState(bool isAdsDisabled)
		{
		}

		// Token: 0x06002F15 RID: 12053 RVA: 0x0000F8BB File Offset: 0x0000DABB
		public bool HasNoAds()
		{
			return false;
		}

		// Token: 0x06002F16 RID: 12054 RVA: 0x0000F8BE File Offset: 0x0000DABE
		public void Dispose()
		{
		}

		// Token: 0x06002F17 RID: 12055 RVA: 0x0000F8C0 File Offset: 0x0000DAC0
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x06002F18 RID: 12056 RVA: 0x0000F8C2 File Offset: 0x0000DAC2
		public void LateUpdate()
		{
		}

		// Token: 0x06002F19 RID: 12057 RVA: 0x0000F8C4 File Offset: 0x0000DAC4
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06002F1A RID: 12058 RVA: 0x0000F8C7 File Offset: 0x0000DAC7
		public void DataSynced()
		{
		}

		// Token: 0x06002F1B RID: 12059 RVA: 0x0000F8C9 File Offset: 0x0000DAC9
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06002F1C RID: 12060 RVA: 0x0000F8CC File Offset: 0x0000DACC
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06002F1D RID: 12061 RVA: 0x0000F8CF File Offset: 0x0000DACF
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06002F1E RID: 12062 RVA: 0x0000F8D1 File Offset: 0x0000DAD1
		public void DeleteData()
		{
		}

		// Token: 0x04001AA4 RID: 6820
		private ISaveLoad<InAppPurchaseHistoryModel> _saveLoad;

		// Token: 0x04001AA5 RID: 6821
		private InAppPurchaseHistoryModel _model;

		// Token: 0x04001AA6 RID: 6822
		private bool _isMarkedForLateUpdate;

		// Token: 0x04001AA7 RID: 6823
		private bool _isDataChangedSinceLastSave;
	}
}
