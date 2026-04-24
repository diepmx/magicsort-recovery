using System;
using System.Threading.Tasks;
using GoogleMobileAds.Ump.Api;
using Modules.Contexts.Application.Ads.Scripts;
using Modules.Infrastructure.Utils.LegalUtils.Scripts;
using UnityEngine;

namespace Modules.Infrastructure.Utils
{
	// Token: 0x020000AF RID: 175
	public class GoogleUmpService : MonoBehaviour
	{
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x000030D7 File Offset: 0x000012D7
		public bool IsInitialized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x000030DA File Offset: 0x000012DA
		public bool CanRequestAds
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x000279AC File Offset: 0x00025BAC
		public ConsentStatus ConsentStatus
		{
			get
			{
				return ConsentStatus.Unknown;
			}
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x000030DD File Offset: 0x000012DD
		public Task InitializeGoogleMobileAdsConsent(AdService adService, IdfaService idfaService)
		{
			return null;
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x000030E0 File Offset: 0x000012E0
		public string GetConsentInfoAsStr()
		{
			return null;
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x000030E3 File Offset: 0x000012E3
		public void Update()
		{
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x000030E5 File Offset: 0x000012E5
		private void LoadAndShowConsentForm()
		{
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x000030E7 File Offset: 0x000012E7
		private void GatherConsent()
		{
		}

		// Token: 0x04000279 RID: 633
		private ConsentStatus _consentStatus;

		// Token: 0x0400027A RID: 634
		private bool _failedInitialization;

		// Token: 0x0400027B RID: 635
		private bool _consentGathered;

		// Token: 0x0400027C RID: 636
		private bool _canRequestAlreadyAfterUpdate;

		// Token: 0x0400027D RID: 637
		private bool _cancelInitialization;

		// Token: 0x0400027E RID: 638
		private float _cancelInitializationTimer;

		// Token: 0x0400027F RID: 639
		private const float _cancelInitializationTimeout = 2.5f;

		// Token: 0x04000280 RID: 640
		private bool _startedToInitialize;

		// Token: 0x04000281 RID: 641
		private string _errorMessage;

		// Token: 0x04000282 RID: 642
		private AdService _adService;

		// Token: 0x04000283 RID: 643
		private IdfaService _idfaService;
	}
}
