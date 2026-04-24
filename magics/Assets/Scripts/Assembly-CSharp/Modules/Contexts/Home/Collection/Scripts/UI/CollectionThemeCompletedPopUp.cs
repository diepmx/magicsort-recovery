using System;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using Modules.Infrastructure.Utils;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A9B RID: 2715
	public class CollectionThemeCompletedPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06005C46 RID: 23622 RVA: 0x0001E12A File Offset: 0x0001C32A
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06005C47 RID: 23623 RVA: 0x0001E12C File Offset: 0x0001C32C
		private void UpdateProgressBar()
		{
		}

		// Token: 0x06005C48 RID: 23624 RVA: 0x0001E12E File Offset: 0x0001C32E
		private void PlayThemeCompletedAnimations()
		{
		}

		// Token: 0x06005C49 RID: 23625 RVA: 0x0001E130 File Offset: 0x0001C330
		private void OnContinueButtonDown()
		{
		}

		// Token: 0x06005C4A RID: 23626 RVA: 0x0001E132 File Offset: 0x0001C332
		private Tween PlayUpdateProgressBarAnimation()
		{
			return null;
		}

		// Token: 0x06005C4B RID: 23627 RVA: 0x0001E135 File Offset: 0x0001C335
		private Tween SetTextAndPlayTextSequence()
		{
			return null;
		}

		// Token: 0x06005C4C RID: 23628 RVA: 0x0001E138 File Offset: 0x0001C338
		private Tween BottomTextScaleIn()
		{
			return null;
		}

		// Token: 0x06005C4D RID: 23629 RVA: 0x0001E13B File Offset: 0x0001C33B
		private Tween BottomTextScaleOut()
		{
			return null;
		}

		// Token: 0x06005C4E RID: 23630 RVA: 0x0001E13E File Offset: 0x0001C33E
		private Tween FadeInBackground()
		{
			return null;
		}

		// Token: 0x06005C4F RID: 23631 RVA: 0x0001E141 File Offset: 0x0001C341
		private Tween FadeOutBackground()
		{
			return null;
		}

		// Token: 0x06005C50 RID: 23632 RVA: 0x0001E144 File Offset: 0x0001C344
		private Tween ThemeViewScaleOut()
		{
			return null;
		}

		// Token: 0x06005C51 RID: 23633 RVA: 0x0001E147 File Offset: 0x0001C347
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06005C52 RID: 23634 RVA: 0x0001E14A File Offset: 0x0001C34A
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06005C53 RID: 23635 RVA: 0x0001E14D File Offset: 0x0001C34D
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04003589 RID: 13705
		[SerializeField]
		private Transform _themeViewParent;

		// Token: 0x0400358A RID: 13706
		[SerializeField]
		private TextMeshPro _themeNameText;

		// Token: 0x0400358B RID: 13707
		[SerializeField]
		private SpriteRenderer _themeIcon;

		// Token: 0x0400358C RID: 13708
		[SerializeField]
		private CollectionProgressView _themeProgressView;

		// Token: 0x0400358D RID: 13709
		[SerializeField]
		private SpriteRenderer _background;

		// Token: 0x0400358E RID: 13710
		[SerializeField]
		private TextMeshPro _bottomText;

		// Token: 0x0400358F RID: 13711
		[SerializeField]
		private TextSequenceAnimator _textSequenceAnimator;

		// Token: 0x04003590 RID: 13712
		[SerializeField]
		private Button _continueButton;

		// Token: 0x04003591 RID: 13713
		[SerializeField]
		private BulkRewardAnimationConfig _animationConfig;

		// Token: 0x04003592 RID: 13714
		[SerializeField]
		private float _progressBarFillDuration;

		// Token: 0x04003593 RID: 13715
		private CollectionThemeData _themeData;

		// Token: 0x04003594 RID: 13716
		private RewardModel _themeReward;

		// Token: 0x04003595 RID: 13717
		private CurrencyView _rewardCurrencyView;

		// Token: 0x04003596 RID: 13718
		private Sequence _sequence;

		// Token: 0x04003597 RID: 13719
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
