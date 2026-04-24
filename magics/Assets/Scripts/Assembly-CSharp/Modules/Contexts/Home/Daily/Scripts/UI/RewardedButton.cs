using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Ads.Scripts;
using Modules.Contexts.GamePlay.UI.LevelWinPopUpNS.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Daily.Scripts.UI
{
	// Token: 0x02000B26 RID: 2854
	public class RewardedButton : MonoBehaviour
	{
		// Token: 0x0600626F RID: 25199 RVA: 0x0002018D File Offset: 0x0001E38D
		private void Awake()
		{
		}

		// Token: 0x06006270 RID: 25200 RVA: 0x0002018F File Offset: 0x0001E38F
		public void OnDestroy()
		{
		}

		// Token: 0x06006271 RID: 25201 RVA: 0x00020191 File Offset: 0x0001E391
		private void ShowLoadingBarIfRewardedNotReady()
		{
		}

		// Token: 0x06006272 RID: 25202 RVA: 0x00020193 File Offset: 0x0001E393
		public Task<bool> ShowRewarded(AdRequestSource source)
		{
			return null;
		}

		// Token: 0x040038C3 RID: 14531
		[SerializeField]
		private LoadingbarView _loadingBarView;

		// Token: 0x040038C4 RID: 14532
		[SerializeField]
		private SpriteRenderer _adSpriteRenderer;
	}
}
