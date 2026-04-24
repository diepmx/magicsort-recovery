using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts
{
	// Token: 0x0200030B RID: 779
	[CreateAssetMenu(fileName = "FailFlowAnimationConfig", menuName = "Configs/FailFlowAnimationConfig", order = 1)]
	public class FailFlowAnimationConfig : ScriptableObject
	{
		// Token: 0x0400076F RID: 1903
		public AnimationCurve TopPanelIntroduceAnimationCurve;

		// Token: 0x04000770 RID: 1904
		[Header("LevelText")]
		public float LevelTextInitialShowDelay;

		// Token: 0x04000771 RID: 1905
		public float LevelTextStuckHideDelay;

		// Token: 0x04000772 RID: 1906
		public float LevelTextQuitShowDelay;

		// Token: 0x04000773 RID: 1907
		public float LevelTextStuckShowDelay;

		// Token: 0x04000774 RID: 1908
		public float LevelTextQuitHideDelay;

		// Token: 0x04000775 RID: 1909
		public float LevelTextShowDuration;

		// Token: 0x04000776 RID: 1910
		public float LevelTextHideDuration;

		// Token: 0x04000777 RID: 1911
		public float LevelIntroduceDelay;

		// Token: 0x04000778 RID: 1912
		public AnimationCurve LevelIntroduceAnimationCurve;

		// Token: 0x04000779 RID: 1913
		[Header("BoosterButtons")]
		public float BoosterInitialShowDelay;

		// Token: 0x0400077A RID: 1914
		public float BoosterQuitShowDelay;

		// Token: 0x0400077B RID: 1915
		public float BoosterQuitHideDelay;

		// Token: 0x0400077C RID: 1916
		public ButtonAnimationDirectionKind BoosterButtonDirection;

		// Token: 0x0400077D RID: 1917
		public AnimationModel LeftBooster;

		// Token: 0x0400077E RID: 1918
		public AnimationModel MiddleBooster;

		// Token: 0x0400077F RID: 1919
		public AnimationModel RightBooster;

		// Token: 0x04000780 RID: 1920
		public float BoosterLevelEnterDuration;

		// Token: 0x04000781 RID: 1921
		public float _stuckPopupBottleEnterDuration;

		// Token: 0x04000782 RID: 1922
		public float _stuckPopupBottleEnterDelay;

		// Token: 0x04000783 RID: 1923
		public Ease _stuckPopupBottleEnterEase;

		// Token: 0x04000784 RID: 1924
		public float _stuckPopupBottlePlayOnDuration;

		// Token: 0x04000785 RID: 1925
		public float _stuckPopupBottlePlayOnDelay;

		// Token: 0x04000786 RID: 1926
		public Ease _stuckPopupBottlePlayOnEase;

		// Token: 0x04000787 RID: 1927
		public float _stuckPopupBottleGiveUpDuration;

		// Token: 0x04000788 RID: 1928
		public float _stuckPopupBottleGiveUpDelay;

		// Token: 0x04000789 RID: 1929
		public AnimationCurve _stuckPopupBottleGiveUpEase;

		// Token: 0x0400078A RID: 1930
		public AnimationModel StuckPopupHeader;

		// Token: 0x0400078B RID: 1931
		public AnimationModel StuckPopupPlayOnButton;

		// Token: 0x0400078C RID: 1932
		public AnimationModel StuckPopupGiveUpButton;

		// Token: 0x0400078D RID: 1933
		public AnimationModel StuckPopUpExitButton;

		// Token: 0x0400078E RID: 1934
		public Vector3 _stuckPopupTopTextOffset;

		// Token: 0x0400078F RID: 1935
		public Vector3 _stuckPopupBottomButtonsOffset;

		// Token: 0x04000790 RID: 1936
		public Vector3 _stuckPopupBottomExitButtonOffset;

		// Token: 0x04000791 RID: 1937
		public AnimationModel StuckPopupFilterBackground;

		// Token: 0x04000792 RID: 1938
		public float StuckPopupBackgroundSwitchDurationOld;

		// Token: 0x04000793 RID: 1939
		public AnimationCurve StuckPopupBackgroundSwitchOldAnimationCurve;

		// Token: 0x04000794 RID: 1940
		public float StuckPopupBackgroundSwitchDurationNew;

		// Token: 0x04000795 RID: 1941
		public AnimationCurve StuckPopupBackgroundSwitchNewAnimationCurve;

		// Token: 0x04000796 RID: 1942
		[Header("StuckAreYouSurePopup")]
		public AnimationModel StuckAreYouSure;

		// Token: 0x04000797 RID: 1943
		public AnimationCurve StuckAreYouSureEnterAnimationCurve;

		// Token: 0x04000798 RID: 1944
		public AnimationCurve StuckAreYouSureMoveDownAnimationCurve;

		// Token: 0x04000799 RID: 1945
		public float StuckAreYouSureMoveDownDuration;

		// Token: 0x0400079A RID: 1946
		public float StuckAreYouSureMoveDownDelay;

		// Token: 0x0400079B RID: 1947
		public float StuckAreYouSureContineBackgroundDelay;

		// Token: 0x0400079C RID: 1948
		public float StuckAreYouSureContineBackgroundDuration;

		// Token: 0x0400079D RID: 1949
		public float StuckAreYouSureCloseButtonScaleDuration;

		// Token: 0x0400079E RID: 1950
		public float _stuckAreYouSureOfferOffset;

		// Token: 0x0400079F RID: 1951
		public float StuckAreYouSureCoinMoveTime;

		// Token: 0x040007A0 RID: 1952
		public float StuckAreYouSureCoinMoveDuration;

		// Token: 0x040007A1 RID: 1953
		public AnimationCurve StuckAreYouSureShowCoinMoveEase;

		// Token: 0x040007A2 RID: 1954
		public AnimationCurve StuckAreYouSureHideCoinMoveEase;

		// Token: 0x040007A3 RID: 1955
		[Header("TryAgain")]
		public AnimationModel TryAgain;

		// Token: 0x040007A4 RID: 1956
		public Vector3 TryAgainInitialScale;

		// Token: 0x040007A5 RID: 1957
		public AnimationCurve TryAgainAnimationCurve;

		// Token: 0x040007A6 RID: 1958
		public float TryAgainQuitEnterDelay;

		// Token: 0x040007A7 RID: 1959
		public float TryAgainStuckEnterDelay;
	}
}
