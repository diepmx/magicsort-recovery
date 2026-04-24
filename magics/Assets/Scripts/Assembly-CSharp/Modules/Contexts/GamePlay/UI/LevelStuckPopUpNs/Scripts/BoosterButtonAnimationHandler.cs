using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts
{
	// Token: 0x0200030A RID: 778
	public class BoosterButtonAnimationHandler : MonoBehaviour
	{
		// Token: 0x06000E45 RID: 3653 RVA: 0x000055CF File Offset: 0x000037CF
		private void Awake()
		{
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x000055D1 File Offset: 0x000037D1
		public void Init(GameUIViewConfig viewConfig, FailFlowAnimationConfig animationConfig)
		{
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x000055D3 File Offset: 0x000037D3
		private void SetParentInitialPositions(int bottleRowCount)
		{
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x000055D5 File Offset: 0x000037D5
		private void OnDestroy()
		{
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x000055D7 File Offset: 0x000037D7
		private void ShowBoosterButtons()
		{
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x000055D9 File Offset: 0x000037D9
		private void PlayLevelEntranceAnimation(int bottleRowCount)
		{
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x000055DB File Offset: 0x000037DB
		private void ShowBoosterButtonsWithLevelStartDelay()
		{
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x000055DD File Offset: 0x000037DD
		private void ShowBoosterButtonsWithQuitDelay()
		{
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x000055DF File Offset: 0x000037DF
		private void ShowBoosterButtonsWithDelay(float delay)
		{
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x000055E1 File Offset: 0x000037E1
		private void HideBoosterButtonsWithQuitDelay()
		{
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x000055E3 File Offset: 0x000037E3
		private void HideBoosterButtons()
		{
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x000055E5 File Offset: 0x000037E5
		private void HideBoosterButtonsImmediately()
		{
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x000055E7 File Offset: 0x000037E7
		private void HideLeftBooster()
		{
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x000055E9 File Offset: 0x000037E9
		private void HideMiddleBooster()
		{
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x000055EB File Offset: 0x000037EB
		private void HideRightBooster()
		{
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x000055ED File Offset: 0x000037ED
		private void HideLeftBoosterImmediately()
		{
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x000055EF File Offset: 0x000037EF
		private void HideMiddleBoosterImmediately()
		{
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x000055F1 File Offset: 0x000037F1
		private void HideRightBoosterImmediately()
		{
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x000055F3 File Offset: 0x000037F3
		private void HideBoosterButtonsImmediatelyAndKillTweens()
		{
		}

		// Token: 0x04000751 RID: 1873
		[SerializeField]
		private Transform _leftBooster;

		// Token: 0x04000752 RID: 1874
		[SerializeField]
		private Transform _middleBooster;

		// Token: 0x04000753 RID: 1875
		[SerializeField]
		private Transform _rightBooster;

		// Token: 0x04000754 RID: 1876
		[SerializeField]
		private Vector3 _screenBottomPosition;

		// Token: 0x04000755 RID: 1877
		[SerializeField]
		private Vector3 _screenRightPosition;

		// Token: 0x04000756 RID: 1878
		[SerializeField]
		private Vector3 _screenLeftPosition;

		// Token: 0x04000757 RID: 1879
		[SerializeField]
		private Transform _leftBoosterDefault;

		// Token: 0x04000758 RID: 1880
		[SerializeField]
		private Transform _middleBoosterDefault;

		// Token: 0x04000759 RID: 1881
		[SerializeField]
		private Transform _rightBoosterDefault;

		// Token: 0x0400075A RID: 1882
		[SerializeField]
		private Transform _leftBoosterWithPanel;

		// Token: 0x0400075B RID: 1883
		[SerializeField]
		private Transform _middleBoosterWithPanel;

		// Token: 0x0400075C RID: 1884
		[SerializeField]
		private Transform _rightBoosterWithPanel;

		// Token: 0x0400075D RID: 1885
		[SerializeField]
		private Transform _panel;

		// Token: 0x0400075E RID: 1886
		[SerializeField]
		private Transform _boostersParent;

		// Token: 0x0400075F RID: 1887
		private FailFlowAnimationConfig _animationConfig;

		// Token: 0x04000760 RID: 1888
		private GameUIViewConfig _viewConfig;

		// Token: 0x04000761 RID: 1889
		private Vector3 _leftBoosterOriginalPosition;

		// Token: 0x04000762 RID: 1890
		private Vector3 _rightBoosterOriginalPosition;

		// Token: 0x04000763 RID: 1891
		private Vector3 _middleBoosterOriginalPosition;

		// Token: 0x04000764 RID: 1892
		private Sequence _showBoostersSequence;

		// Token: 0x04000765 RID: 1893
		private Sequence _hideBoostersSequence;

		// Token: 0x04000766 RID: 1894
		private Tween _leftHideBoosterTween;

		// Token: 0x04000767 RID: 1895
		private Tween _rightHideBoosterTween;

		// Token: 0x04000768 RID: 1896
		private Tween _middleHideBoosterTween;

		// Token: 0x04000769 RID: 1897
		private Tween _panelHideBoosterTween;

		// Token: 0x0400076A RID: 1898
		private Tween _leftEnterBoosterTween;

		// Token: 0x0400076B RID: 1899
		private Tween _rightEnterBoosterTween;

		// Token: 0x0400076C RID: 1900
		private Tween _middleEnterBoosterTween;

		// Token: 0x0400076D RID: 1901
		private Tween _panelTween;

		// Token: 0x0400076E RID: 1902
		private Tween _boostersParentTween;
	}
}
