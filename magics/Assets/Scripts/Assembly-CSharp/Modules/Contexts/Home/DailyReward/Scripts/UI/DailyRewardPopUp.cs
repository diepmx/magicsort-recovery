using System;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Home.DailyReward.Scripts.Commands;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.DailyReward.Scripts.UI
{
	// Token: 0x02000A5C RID: 2652
	public class DailyRewardPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06005A12 RID: 23058 RVA: 0x0001D7CA File Offset: 0x0001B9CA
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005A13 RID: 23059 RVA: 0x0001D7CD File Offset: 0x0001B9CD
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06005A14 RID: 23060 RVA: 0x0001D7CF File Offset: 0x0001B9CF
		private void OnHatClicked(DailyRewardPopUpHatView hatView, int hatIndex)
		{
		}

		// Token: 0x06005A15 RID: 23061 RVA: 0x0001D7D1 File Offset: 0x0001B9D1
		private void DarkenUnselectedHats(DailyRewardPopUpHatView selectedHatView)
		{
		}

		// Token: 0x06005A16 RID: 23062 RVA: 0x0001D7D3 File Offset: 0x0001B9D3
		private Sequence PlayMoveAnimation(CurrencyView currencyView)
		{
			return null;
		}

		// Token: 0x06005A17 RID: 23063 RVA: 0x0001D7D6 File Offset: 0x0001B9D6
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005A18 RID: 23064 RVA: 0x0001D7D9 File Offset: 0x0001B9D9
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0400339D RID: 13213
		[SerializeField]
		private SpriteRenderer _rewardCollectBackground;

		// Token: 0x0400339E RID: 13214
		[SerializeField]
		private BulkRewardAnimationConfig _animationConfig;

		// Token: 0x0400339F RID: 13215
		[SerializeField]
		private float _rewardsCollectDuration;

		// Token: 0x040033A0 RID: 13216
		[SerializeField]
		private Vector3 _rewardsCollectPosition;

		// Token: 0x040033A1 RID: 13217
		[SerializeField]
		private AnimationCurve _rewardMoveCurve;

		// Token: 0x040033A2 RID: 13218
		[SerializeField]
		private float _rewardScaleDuration;

		// Token: 0x040033A3 RID: 13219
		[SerializeField]
		private AnimationCurve _rewardScaleCurve;

		// Token: 0x040033A4 RID: 13220
		private DailyRewardService _dailyRewardService;

		// Token: 0x040033A5 RID: 13221
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x040033A6 RID: 13222
		private DailyRewardPopUpHatView[] _hatViews;

		// Token: 0x040033A7 RID: 13223
		private DailyRewardPopUpImpressionSource _impressionSource;

		// Token: 0x040033A8 RID: 13224
		private const string event_ended_text = "Daily Bonus event has ended!";
	}
}
