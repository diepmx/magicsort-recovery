using System;
using DG.Tweening;
using Modules.Infrastructure.Utils;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelWinPopUpNS.Scripts
{
	// Token: 0x020002EE RID: 750
	public class LevelWinEntranceAnimator : MonoBehaviour
	{
		// Token: 0x06000DB4 RID: 3508 RVA: 0x000053C1 File Offset: 0x000035C1
		public void PlayAnimation(bool isDaily, int level, bool isFirstTry, int streakCount, bool isHard, bool isSuperHard)
		{
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x000053C3 File Offset: 0x000035C3
		public void PlayPerfectText()
		{
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x000053C5 File Offset: 0x000035C5
		public void OnHide()
		{
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x000053C7 File Offset: 0x000035C7
		private bool IsWithCauldron()
		{
			return false;
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x000053CA File Offset: 0x000035CA
		private int GetCoinRewardAmount(bool isDaily)
		{
			return 0;
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x000053CD File Offset: 0x000035CD
		private void PlayEarned2XCoinAnimation()
		{
		}

		// Token: 0x040006AF RID: 1711
		[SerializeField]
		private Animator _animator;

		// Token: 0x040006B0 RID: 1712
		[SerializeField]
		private string _soloCoinEntranceAnimationKey;

		// Token: 0x040006B1 RID: 1713
		[SerializeField]
		private string _coinWithCauldronEntranceAnimationKey;

		// Token: 0x040006B2 RID: 1714
		[SerializeField]
		private GameObject _oneReward;

		// Token: 0x040006B3 RID: 1715
		[SerializeField]
		private GameObject _twoReward;

		// Token: 0x040006B4 RID: 1716
		[SerializeField]
		private LevelWinCoinRewardView _soloCoinText;

		// Token: 0x040006B5 RID: 1717
		[SerializeField]
		private LevelWinCoinRewardView _coinWithCauldronText;

		// Token: 0x040006B6 RID: 1718
		[SerializeField]
		private TextMeshPro _x2CoinText;

		// Token: 0x040006B7 RID: 1719
		[SerializeField]
		private float _showX2CoinDuration;

		// Token: 0x040006B8 RID: 1720
		[SerializeField]
		private Transform _show2XCoinInitialPosition;

		// Token: 0x040006B9 RID: 1721
		[SerializeField]
		private AnimationCurve _show2XCoinAnimationCurve;

		// Token: 0x040006BA RID: 1722
		[SerializeField]
		private TextSequenceAnimator _textSequenceAnimator;

		// Token: 0x040006BB RID: 1723
		[SerializeField]
		private TextSequenceAnimator _textSequenceAnimator2;

		// Token: 0x040006BC RID: 1724
		private Tween _showX2CoinTween;
	}
}
