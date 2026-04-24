using System;
using AdjustSdk;
using Modules.Contexts.Application.Ads.Scripts.ConfigService;
using Modules.Contexts.Application.Player.Scripts;
using UnityEngine;

namespace Modules.Contexts.Application.TrackingSystems.Scripts
{
	// Token: 0x02000B55 RID: 2901
	public class AdjustInitializer : MonoBehaviour
	{
		// Token: 0x060063CD RID: 25549 RVA: 0x0002077E File Offset: 0x0001E97E
		public void SetServices(IPlayerService playerService, AdConfigService adConfigService)
		{
		}

		// Token: 0x060063CE RID: 25550 RVA: 0x00020780 File Offset: 0x0001E980
		public void InitializeAdjust()
		{
		}

		// Token: 0x060063CF RID: 25551 RVA: 0x00020782 File Offset: 0x0001E982
		private void OnGetAdid(string adid)
		{
		}

		// Token: 0x060063D0 RID: 25552 RVA: 0x00020784 File Offset: 0x0001E984
		private void OnGetAttribution(AdjustAttribution attribution)
		{
		}

		// Token: 0x060063D1 RID: 25553 RVA: 0x00020786 File Offset: 0x0001E986
		private void OnAttributionChanged(AdjustAttribution attribution)
		{
		}

		// Token: 0x060063D2 RID: 25554 RVA: 0x00020788 File Offset: 0x0001E988
		public void Update()
		{
		}

		// Token: 0x060063D3 RID: 25555 RVA: 0x0002078A File Offset: 0x0001E98A
		private void OnAttribution(AdjustAttribution attribution)
		{
		}

		// Token: 0x040039B3 RID: 14771
		private string AdjustAppToken;

		// Token: 0x040039B4 RID: 14772
		private string FacebookAppId;

		// Token: 0x040039B5 RID: 14773
		private string _adid;

		// Token: 0x040039B6 RID: 14774
		private IPlayerService _playerService;

		// Token: 0x040039B7 RID: 14775
		private AdConfigService _adConfigService;

		// Token: 0x040039B8 RID: 14776
		private AdjustAttributionModel _adjustAttributionModel;

		// Token: 0x040039B9 RID: 14777
		private bool _isAttributionModelSynced;
	}
}
