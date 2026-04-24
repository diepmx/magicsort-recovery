using System;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;
using UnityEngine.Serialization;

namespace Modules.Contexts.GamePlay.UI.LevelWinPopUpNS.Scripts
{
	// Token: 0x020002EB RID: 747
	public class LevelCongratsPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06000D9E RID: 3486 RVA: 0x00005380 File Offset: 0x00003580
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x00005382 File Offset: 0x00003582
		private void PlayAnimationWithoutAds()
		{
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x00005384 File Offset: 0x00003584
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x00005387 File Offset: 0x00003587
		private void OnTap()
		{
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x00005389 File Offset: 0x00003589
		private void OpenInputs()
		{
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x0000538B File Offset: 0x0000358B
		private void OnAnimationsDoneWithoutAds()
		{
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x0000538D File Offset: 0x0000358D
		private void PlayAnimationWithAds()
		{
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x0000538F File Offset: 0x0000358F
		private void TryShowInterAndOpenLevelWinPopUp()
		{
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x00005391 File Offset: 0x00003591
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x00005394 File Offset: 0x00003594
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0400069A RID: 1690
		private Tween _autoCloseTween;

		// Token: 0x0400069B RID: 1691
		private Tween _openInputTween;

		// Token: 0x0400069C RID: 1692
		private Tween _showAdsTween;

		// Token: 0x0400069D RID: 1693
		[SerializeField]
		private Animator _animator;

		// Token: 0x0400069E RID: 1694
		[SerializeField]
		private Button _tapButton;

		// Token: 0x0400069F RID: 1695
		private bool _isAdsReady;

		// Token: 0x040006A0 RID: 1696
		[SerializeField]
		private float _animationsDuration;

		// Token: 0x040006A1 RID: 1697
		[SerializeField]
		private float _openInputsAt;

		// Token: 0x040006A2 RID: 1698
		[SerializeField]
		private string _animationWithAdsAnimationKey;

		// Token: 0x040006A3 RID: 1699
		[SerializeField]
		private string _animationWithoutAdsAnimationKey;

		// Token: 0x040006A4 RID: 1700
		[SerializeField]
		[FormerlySerializedAs("_animationDurationWithoutAds")]
		private float _animationDurationWithAds;

		// Token: 0x040006A5 RID: 1701
		private LevelCongratsPopUpArguments _levelCongratsPopUpArguments;
	}
}
