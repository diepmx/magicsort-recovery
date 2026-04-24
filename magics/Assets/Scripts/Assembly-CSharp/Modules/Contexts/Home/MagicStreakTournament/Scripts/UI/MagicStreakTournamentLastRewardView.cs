using System;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI
{
	// Token: 0x02000892 RID: 2194
	public class MagicStreakTournamentLastRewardView : MonoBehaviour
	{
		// Token: 0x06004715 RID: 18197 RVA: 0x00017337 File Offset: 0x00015537
		private void Awake()
		{
		}

		// Token: 0x06004716 RID: 18198 RVA: 0x00017339 File Offset: 0x00015539
		public void Show(RewardModel rewardModel)
		{
		}

		// Token: 0x06004717 RID: 18199 RVA: 0x0001733B File Offset: 0x0001553B
		[Button]
		public void TestShow()
		{
		}

		// Token: 0x06004718 RID: 18200 RVA: 0x0001733D File Offset: 0x0001553D
		public void Hide()
		{
		}

		// Token: 0x06004719 RID: 18201 RVA: 0x0001733F File Offset: 0x0001553F
		private void RecycleCurrentCurrencyView()
		{
		}

		// Token: 0x0600471A RID: 18202 RVA: 0x00017341 File Offset: 0x00015541
		public void Dispose()
		{
		}

		// Token: 0x040028A7 RID: 10407
		[SerializeField]
		private GameObject _toolTipContainer;

		// Token: 0x040028A8 RID: 10408
		[SerializeField]
		private Transform _rewardContainer;

		// Token: 0x040028A9 RID: 10409
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x040028AA RID: 10410
		[SerializeField]
		private Button _rewardsListOpenButton;

		// Token: 0x040028AB RID: 10411
		[SerializeField]
		private float _lastRewardContainerScaleDuration;

		// Token: 0x040028AC RID: 10412
		[SerializeField]
		private AnimationCurve _scaleInCurve;

		// Token: 0x040028AD RID: 10413
		[SerializeField]
		private AnimationCurve _scaleOutCurve;

		// Token: 0x040028AE RID: 10414
		private Tween _scaleTween;

		// Token: 0x040028AF RID: 10415
		private CurrencyView _currentCurrencyView;
	}
}
