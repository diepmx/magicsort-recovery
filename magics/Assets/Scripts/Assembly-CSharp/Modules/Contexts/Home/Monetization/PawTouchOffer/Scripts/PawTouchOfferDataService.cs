using System;
using JetBrains.Annotations;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.PawTouchOffer.Scripts
{
	// Token: 0x020007B6 RID: 1974
	public class PawTouchOfferDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x06003EE9 RID: 16105 RVA: 0x00014B3D File Offset: 0x00012D3D
		public PawTouchOfferDataService(ISaveLoad<PawTouchOfferData> saveLoad)
		{
		}

		// Token: 0x06003EEA RID: 16106 RVA: 0x00014B45 File Offset: 0x00012D45
		public void Initialize()
		{
		}

		// Token: 0x06003EEB RID: 16107 RVA: 0x00014B47 File Offset: 0x00012D47
		public void Dispose()
		{
		}

		// Token: 0x06003EEC RID: 16108 RVA: 0x00014B49 File Offset: 0x00012D49
		public void LateUpdate()
		{
		}

		// Token: 0x06003EED RID: 16109 RVA: 0x00014B4B File Offset: 0x00012D4B
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06003EEE RID: 16110 RVA: 0x00014B4E File Offset: 0x00012D4E
		public void DataSynced()
		{
		}

		// Token: 0x06003EEF RID: 16111 RVA: 0x00014B50 File Offset: 0x00012D50
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06003EF0 RID: 16112 RVA: 0x00014B53 File Offset: 0x00012D53
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06003EF1 RID: 16113 RVA: 0x00014B56 File Offset: 0x00012D56
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06003EF2 RID: 16114 RVA: 0x00014B58 File Offset: 0x00012D58
		public void DeleteData()
		{
		}

		// Token: 0x06003EF3 RID: 16115 RVA: 0x00014B5A File Offset: 0x00012D5A
		private void MarkDataForLateUpdate(bool shouldSyncWithBackend)
		{
		}

		// Token: 0x06003EF4 RID: 16116 RVA: 0x00014B5C File Offset: 0x00012D5C
		[CanBeNull]
		public string GetEventId()
		{
			return null;
		}

		// Token: 0x06003EF5 RID: 16117 RVA: 0x00014B5F File Offset: 0x00012D5F
		public void SetEventID(string eventId)
		{
		}

		// Token: 0x06003EF6 RID: 16118 RVA: 0x00014B61 File Offset: 0x00012D61
		[CanBeNull]
		public PawTouchOfferPackage GetOfferPackage()
		{
			return null;
		}

		// Token: 0x06003EF7 RID: 16119 RVA: 0x00014B64 File Offset: 0x00012D64
		public void SetOfferPackage(PawTouchOfferPackage offerPackage)
		{
		}

		// Token: 0x06003EF8 RID: 16120 RVA: 0x00014B66 File Offset: 0x00012D66
		public bool IsPurchased()
		{
			return false;
		}

		// Token: 0x06003EF9 RID: 16121 RVA: 0x00014B69 File Offset: 0x00012D69
		public void SetIsPurchased(bool isPurchased)
		{
		}

		// Token: 0x06003EFA RID: 16122 RVA: 0x00014B6B File Offset: 0x00012D6B
		public bool IsShowed()
		{
			return false;
		}

		// Token: 0x06003EFB RID: 16123 RVA: 0x00014B6E File Offset: 0x00012D6E
		public void SetIsShowed(bool isShowed)
		{
		}

		// Token: 0x06003EFC RID: 16124 RVA: 0x00014B70 File Offset: 0x00012D70
		public long GetShowEndDate()
		{
			return 0L;
		}

		// Token: 0x06003EFD RID: 16125 RVA: 0x00014B74 File Offset: 0x00012D74
		public void SetShowEndDate(long showEndDateUnixSeconds)
		{
		}

		// Token: 0x06003EFE RID: 16126 RVA: 0x00014B76 File Offset: 0x00012D76
		public bool IsClaimSent()
		{
			return false;
		}

		// Token: 0x06003EFF RID: 16127 RVA: 0x00014B79 File Offset: 0x00012D79
		public void SetIsClaimSent(bool isClaimSent)
		{
		}

		// Token: 0x06003F00 RID: 16128 RVA: 0x00014B7B File Offset: 0x00012D7B
		public int GetEventType()
		{
			return 0;
		}

		// Token: 0x06003F01 RID: 16129 RVA: 0x00014B7E File Offset: 0x00012D7E
		public void SetEventType(int eventType)
		{
		}

		// Token: 0x06003F02 RID: 16130 RVA: 0x00014B80 File Offset: 0x00012D80
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x06003F03 RID: 16131 RVA: 0x00014B83 File Offset: 0x00012D83
		public void SetSegment(string segment)
		{
		}

		// Token: 0x06003F04 RID: 16132 RVA: 0x00014B85 File Offset: 0x00012D85
		public long GetEndDate()
		{
			return 0L;
		}

		// Token: 0x06003F05 RID: 16133 RVA: 0x00014B89 File Offset: 0x00012D89
		public void SetEndDate(long endDate)
		{
		}

		// Token: 0x040023F2 RID: 9202
		private readonly ISaveLoad<PawTouchOfferData> _saveLoad;

		// Token: 0x040023F3 RID: 9203
		private PawTouchOfferData _model;

		// Token: 0x040023F4 RID: 9204
		private bool _isMarkedForLateUpdate;

		// Token: 0x040023F5 RID: 9205
		private bool _isDataChangedSinceLastSave;
	}
}
