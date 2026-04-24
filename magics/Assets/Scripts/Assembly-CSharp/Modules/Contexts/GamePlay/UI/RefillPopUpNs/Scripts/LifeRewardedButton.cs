using System;
using Modules.Contexts.Application.Ads.Scripts;
using Modules.Contexts.GamePlay.UI.LevelWinPopUpNS.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.RefillPopUpNs.Scripts
{
	// Token: 0x020002DC RID: 732
	public class LifeRewardedButton : MonoBehaviour
	{
		// Token: 0x06000D51 RID: 3409 RVA: 0x00005245 File Offset: 0x00003445
		private void Awake()
		{
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x00005247 File Offset: 0x00003447
		private void OnDestroy()
		{
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x00005249 File Offset: 0x00003449
		public void Show()
		{
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x0000524B File Offset: 0x0000344B
		private void ShowLoadingBarIfRewardedNotReady()
		{
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x0000524D File Offset: 0x0000344D
		public void Hide()
		{
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x0000524F File Offset: 0x0000344F
		private void ShowRewardedToEarnLife()
		{
		}

		// Token: 0x04000661 RID: 1633
		[SerializeField]
		private Button _button;

		// Token: 0x04000662 RID: 1634
		[SerializeField]
		private LoadingbarView _loadingbarView;

		// Token: 0x04000663 RID: 1635
		private AdService _adService;
	}
}
