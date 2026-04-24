using System;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Application.Ads.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelWinPopUpNS.Scripts
{
	// Token: 0x020002F4 RID: 756
	public class Rewarded2xButton : MonoBehaviour
	{
		// Token: 0x06000DD3 RID: 3539 RVA: 0x00005440 File Offset: 0x00003640
		public void Awake()
		{
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x00005442 File Offset: 0x00003642
		private void Initialize()
		{
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x00005444 File Offset: 0x00003644
		[Button]
		public void ShowWithAnimation(float delay, int earnedCoinsFromWin)
		{
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x00005446 File Offset: 0x00003646
		private void ShowLoadingBarIfRewardedNotReady()
		{
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x00005448 File Offset: 0x00003648
		public void Hide()
		{
		}

		// Token: 0x06000DD8 RID: 3544 RVA: 0x0000544A File Offset: 0x0000364A
		private void ShowRewardedToEarn2XCoin()
		{
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x0000544C File Offset: 0x0000364C
		public void OnDestroy()
		{
		}

		// Token: 0x040006EA RID: 1770
		[SerializeField]
		private Button _button;

		// Token: 0x040006EB RID: 1771
		[SerializeField]
		private float _showDuration;

		// Token: 0x040006EC RID: 1772
		[SerializeField]
		private AnimationCurve _showAnimationCurve;

		// Token: 0x040006ED RID: 1773
		private Tween _showTween;

		// Token: 0x040006EE RID: 1774
		private bool _isInitialized;

		// Token: 0x040006EF RID: 1775
		[SerializeField]
		private LoadingbarView _loadingbarView;

		// Token: 0x040006F0 RID: 1776
		private AdService _adService;

		// Token: 0x040006F1 RID: 1777
		private RewardService _rewardService;

		// Token: 0x040006F2 RID: 1778
		private IPlayerService _playerService;

		// Token: 0x040006F3 RID: 1779
		private ILevelModelService _levelModelService;

		// Token: 0x040006F4 RID: 1780
		private int _earnedCoinsFromWin;

		// Token: 0x040006F5 RID: 1781
		[SerializeField]
		private TextMeshPro _coinsToEarnText;
	}
}
