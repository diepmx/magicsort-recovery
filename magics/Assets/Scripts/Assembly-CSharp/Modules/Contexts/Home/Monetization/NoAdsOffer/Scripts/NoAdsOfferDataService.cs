using System;
using JetBrains.Annotations;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.NoAdsOffer.Scripts
{
	// Token: 0x020007E4 RID: 2020
	public class NoAdsOfferDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, IDeletable
	{
		// Token: 0x06004076 RID: 16502 RVA: 0x0001531A File Offset: 0x0001351A
		public NoAdsOfferDataService(ISaveLoad<NoAdsOfferModel> saveLoad)
		{
		}

		// Token: 0x06004077 RID: 16503 RVA: 0x00015322 File Offset: 0x00013522
		public void Initialize()
		{
		}

		// Token: 0x06004078 RID: 16504 RVA: 0x00015324 File Offset: 0x00013524
		public void Dispose()
		{
		}

		// Token: 0x06004079 RID: 16505 RVA: 0x00015326 File Offset: 0x00013526
		public void LateUpdate()
		{
		}

		// Token: 0x0600407A RID: 16506 RVA: 0x00015328 File Offset: 0x00013528
		public void CacheBackendResponse(NoAdsOfferResponse responseData)
		{
		}

		// Token: 0x0600407B RID: 16507 RVA: 0x0001532A File Offset: 0x0001352A
		public void ClearBackendResponse()
		{
		}

		// Token: 0x0600407C RID: 16508 RVA: 0x0001532C File Offset: 0x0001352C
		[CanBeNull]
		public NoAdsOfferResponse GetCachedResponse()
		{
			return null;
		}

		// Token: 0x0600407D RID: 16509 RVA: 0x0001532F File Offset: 0x0001352F
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x0600407E RID: 16510 RVA: 0x00015332 File Offset: 0x00013532
		public bool IsStartTimePassed()
		{
			return false;
		}

		// Token: 0x0600407F RID: 16511 RVA: 0x00015335 File Offset: 0x00013535
		public long GetEndTime()
		{
			return 0L;
		}

		// Token: 0x06004080 RID: 16512 RVA: 0x00015339 File Offset: 0x00013539
		public void DeleteData()
		{
		}

		// Token: 0x040024B5 RID: 9397
		private readonly ISaveLoad<NoAdsOfferModel> _saveLoad;

		// Token: 0x040024B6 RID: 9398
		private NoAdsOfferModel _model;

		// Token: 0x040024B7 RID: 9399
		private bool _isMarkedForLateUpdate;
	}
}
