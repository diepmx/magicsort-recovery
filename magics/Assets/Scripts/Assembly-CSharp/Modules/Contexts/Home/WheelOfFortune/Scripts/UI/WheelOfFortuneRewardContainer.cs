using System;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004B6 RID: 1206
	public class WheelOfFortuneRewardContainer : MonoBehaviour
	{
		// Token: 0x0600227F RID: 8831 RVA: 0x0000BB5F File Offset: 0x00009D5F
		public void SetReward(RewardModel rewardModel)
		{
		}

		// Token: 0x06002280 RID: 8832 RVA: 0x0000BB61 File Offset: 0x00009D61
		private void PrepareChosenRewardAnimation()
		{
		}

		// Token: 0x06002281 RID: 8833 RVA: 0x0000BB63 File Offset: 0x00009D63
		[Button]
		public Sequence PlayChosenRewardAnimation()
		{
			return null;
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x0000BB66 File Offset: 0x00009D66
		private Sequence ScaleAndMoveToTarget()
		{
			return null;
		}

		// Token: 0x06002283 RID: 8835 RVA: 0x0000BB69 File Offset: 0x00009D69
		private Sequence OnRewardReachedToTarget()
		{
			return null;
		}

		// Token: 0x06002284 RID: 8836 RVA: 0x0000BB6C File Offset: 0x00009D6C
		[Button]
		private void CachePathPoints()
		{
		}

		// Token: 0x06002285 RID: 8837 RVA: 0x0000BB6E File Offset: 0x00009D6E
		[Button]
		private void Reset()
		{
		}

		// Token: 0x06002286 RID: 8838 RVA: 0x0000BB70 File Offset: 0x00009D70
		private Tween SetRewardScale(Vector3 scale, float duration = 0f)
		{
			return null;
		}

		// Token: 0x06002287 RID: 8839 RVA: 0x0000BB73 File Offset: 0x00009D73
		[Button]
		private Sequence PlayRevealAnimation()
		{
			return null;
		}

		// Token: 0x06002288 RID: 8840 RVA: 0x0000BB76 File Offset: 0x00009D76
		[Button]
		private void PlayClaimRewardAnimation()
		{
		}

		// Token: 0x06002289 RID: 8841 RVA: 0x0000BB78 File Offset: 0x00009D78
		private void SubscribeButton()
		{
		}

		// Token: 0x0600228A RID: 8842 RVA: 0x0000BB7A File Offset: 0x00009D7A
		private void UnsubscribeButton()
		{
		}

		// Token: 0x0600228B RID: 8843 RVA: 0x0000BB7C File Offset: 0x00009D7C
		public void Dispose()
		{
		}

		// Token: 0x0400125D RID: 4701
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400125E RID: 4702
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x0400125F RID: 4703
		[SerializeField]
		private Transform _currencyContainer;

		// Token: 0x04001260 RID: 4704
		[SerializeField]
		private int _rewardIndex;

		// Token: 0x04001261 RID: 4705
		[SerializeField]
		private Transform _rewardContainer;

		// Token: 0x04001262 RID: 4706
		[SerializeField]
		private Vector3[] _pathPoints;

		// Token: 0x04001263 RID: 4707
		[SerializeField]
		private WheelOfFortuneAnimationConfig _animationConfig;

		// Token: 0x04001264 RID: 4708
		[SerializeField]
		private WheelOfFortuneTapToClaimView _tapToClaimView;

		// Token: 0x04001265 RID: 4709
		[SerializeField]
		private Transform[] _pathTransforms;

		// Token: 0x04001266 RID: 4710
		private CurrencyView _currentCurrencyView;

		// Token: 0x04001267 RID: 4711
		private Transform _currentCurrencyViewTransform;

		// Token: 0x04001268 RID: 4712
		private WheelOfFortuneRewardVFX _rewardVFX;

		// Token: 0x04001269 RID: 4713
		private RewardModel _rewardModel;

		// Token: 0x0400126A RID: 4714
		private Sequence _revealSequence;
	}
}
